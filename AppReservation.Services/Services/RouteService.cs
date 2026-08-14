using AppReservation.DAL;
using AppReservation.Model;
using AppReservation.Services.DTO.Route;
using AppReservation.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Services
{
    public class RouteService : IRouteService
    {
        private readonly MyDbContext _context;
        private readonly IMapper _mapper;

        public RouteService(MyDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RouteDto>> GetAllAsync()
        {
            var routes = await _context.Routes
                .Include(r => r.Train)
                .Include(r => r.StationRoutes)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<IEnumerable<RouteDto>>(routes);
        }

        public async Task<IEnumerable<RouteDto>> SearchRoutesAsync(int fromStationId, int toStationId, DateTime date)
        {
            if (fromStationId <= 0 || toStationId <= 0)
            {
                return Enumerable.Empty<RouteDto>();
            }

            if (fromStationId == toStationId)
            {
                throw new InvalidOperationException("Stacja początkowa i końcowa nie mogą być takie same.");
            }

            var routes = await _context.Routes
                .Include(r => r.Train)
                .Include(r => r.StationRoutes)
                .AsNoTracking()
                // ignoruje czas, tylko data
                .Where(r => r.Date.Date == date.Date)
                .Where(r => r.StationRoutes.Any(sr => sr.StationId == fromStationId))
                .Where(r => r.StationRoutes.Any(sr => sr.StationId == toStationId))
                .ToListAsync();

            var validRoutes = routes.Where(r =>
            {
                var startStation = r.StationRoutes.FirstOrDefault(sr => sr.StationId == fromStationId);
                var endStation = r.StationRoutes.FirstOrDefault(sr => sr.StationId == toStationId);

                if (startStation == null || endStation == null) return false;

                return startStation.Order < endStation.Order;
            });

            return _mapper.Map<IEnumerable<RouteDto>>(validRoutes);
        }

        public async Task<RouteDetailsDto?> GetByIdAsync(int id)
        {
            if (id <= 0) return null;

            var route = await _context.Routes
                .Include(r => r.Train)
                .Include(r => r.StationRoutes)
                    .ThenInclude(sr => sr.Station) // pobranie nazwy stacji
                .Include(r => r.Reservations)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RouteId == id);

            if (route == null) return null;

            return _mapper.Map<RouteDetailsDto>(route);
        }

        public async Task<RouteDto> CreateAsync(RouteCreateDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "Dane trasy nie mogą być puste.");
            }

            if (string.IsNullOrWhiteSpace(dto.TrainId))
            {
                throw new InvalidOperationException("Należy wskazać pociąg przypisany do tej trasy.");
            }

            bool trainExists = await _context.Trains.AnyAsync(t => t.TrainId == dto.TrainId);
            if (!trainExists)
            {
                throw new InvalidOperationException($"Pociąg o identyfikatorze '{dto.TrainId}' nie istnieje.");
            }

            if (dto.Date == default)
            {
                throw new InvalidOperationException("Wprowadzona data i godzina odjazdu są nieprawidłowe.");
            }

            bool trainConflict = await _context.Routes
                .AnyAsync(r => r.TrainId == dto.TrainId && r.Date == dto.Date);
            if (trainConflict)
            {
                throw new InvalidOperationException($"Pociąg '{dto.TrainId}' ma już zaplanowaną inną trasę w tym samym terminie ({dto.Date:dd.MM.yyyy HH:mm}).");
            }

            var entity = _mapper.Map<Route>(dto);

            await _context.Routes.AddAsync(entity);
            await _context.SaveChangesAsync();

            var createdRoute = await _context.Routes
                .Include(r => r.Train)
                .Include(r => r.StationRoutes)
                .FirstOrDefaultAsync(r => r.RouteId == entity.RouteId);

            return _mapper.Map<RouteDto>(createdRoute ?? entity);
        }

        public async Task<bool> UpdateAsync(int id, RouteUpdateDto dto)
        {
            if (id <= 0 || dto == null) return false;

            var existingRoute = await _context.Routes.FindAsync(id);
            if (existingRoute == null) return false;

            if (string.IsNullOrWhiteSpace(dto.TrainId))
            {
                throw new InvalidOperationException("Id pociągu nie może być pusty.");
            }

            bool trainExists = await _context.Trains.AnyAsync(t => t.TrainId == dto.TrainId);
            if (!trainExists)
            {
                throw new InvalidOperationException($"Pociąg o id '{dto.TrainId}' nie istnieje.");
            }

            bool hasActiveReservations = existingRoute.Reservations
                .Any(r => r.State != "Anulowana" && r.State != "Cancelled");
            if (existingRoute.TrainId != dto.TrainId && hasActiveReservations)
            {
                throw new InvalidOperationException("Nie można zmienić pociągu dla tej trasy, ponieważ istnieją na nią aktywne rezerwacje miejsc.");
            }

            bool trainConflict = await _context.Routes
                .AnyAsync(r => r.TrainId == dto.TrainId && r.Date == dto.Date && r.RouteId != id);
            if (trainConflict)
            {
                throw new InvalidOperationException($"Pociąg '{dto.TrainId}' ma już zaplanowaną inną trasę w wybranym terminie.");
            }

            _mapper.Map(dto, existingRoute);
            _context.Routes.Update(existingRoute);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0) return false;

            var route = await _context.Routes
                .Include(r => r.Reservations)
                .Include(r => r.StationRoutes)
                .FirstOrDefaultAsync(r => r.RouteId == id);

            if (route == null) return false;

            // zostawić? do przemyślenia
            bool hasActiveReservations = route.Reservations
                .Any(r => r.State != "Anulowana");
            if (hasActiveReservations)
            {
                throw new InvalidOperationException("Nie można usunąć tej trasy, ponieważ istnieją na nią aktywne rezerwacje miejsc.");
            }

            _context.Routes.Remove(route);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
