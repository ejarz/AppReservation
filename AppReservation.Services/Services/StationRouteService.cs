using AppReservation.DAL;
using AppReservation.Model;
using AppReservation.Services.DTO;
using AppReservation.Services.DTO.StationRoute;
using AppReservation.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Services
{
    public class StationRouteService : IStationRouteService
    {
        private readonly MyDbContext _context;
        private readonly IMapper _mapper;

        public StationRouteService(MyDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StationRouteDto>> GetByRouteIdAsync(int routeId)
        {
            if (routeId <= 0) return Enumerable.Empty<StationRouteDto>();

            var stationRoutes = await _context.StationRoutes
                .Include(sr => sr.Station)
                .Include(sr => sr.Route)
                .Where(sr => sr.RouteId == routeId)
                .OrderBy(sr => sr.Order)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<IEnumerable<StationRouteDto>>(stationRoutes);
        }

        public async Task<StationRouteDetailsDto?> GetByIdAsync(int id)
        {
            if (id <= 0) return null;

            var stationRoute = await _context.StationRoutes
                .Include(sr => sr.Station)
                .Include(sr => sr.Route)
                .AsNoTracking()
                .FirstOrDefaultAsync(sr => sr.StationRouteId == id);

            if (stationRoute == null) return null;

            return _mapper.Map<StationRouteDetailsDto>(stationRoute);
        }

        public async Task<StationRouteDto> CreateAsync(int routeId, StationRouteCreateDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "Dane przystanku nie mogą być puste.");
            }

            if (routeId <= 0 || dto.StationId <= 0)
            {
                throw new InvalidOperationException("Wymagane jest poprawne ID trasy oraz stacji.");
            }

            var routeExists = await _context.Routes.AnyAsync(r => r.RouteId == routeId);
            
            if (!routeExists)
            {
                throw new InvalidOperationException($"Trasa o ID {routeId} nie istnieje.");
            }

            var stationExists = await _context.Stations.AnyAsync(s => s.StationId == dto.StationId);
            if (!stationExists)
            {
                throw new InvalidOperationException($"Stacja o ID {dto.StationId} nie istnieje w bazie danych.");
            }

            bool stationAlreadyOnRoute = await _context.StationRoutes
                .AnyAsync(sr => sr.RouteId == routeId && sr.StationId == dto.StationId);

            if (stationAlreadyOnRoute)
            {
                throw new InvalidOperationException($"Stacja o ID {dto.StationId} znajduje się już na tej trasie.");
            }

            if (dto.Order <= 0)
            {
                throw new InvalidOperationException("Kolejność przystanku (Order) musi być liczbą większą od zera.");
            }

            bool orderTaken = await _context.StationRoutes
                .AnyAsync(sr => sr.RouteId == routeId && sr.Order == dto.Order);
            if (orderTaken)
            {
                throw new InvalidOperationException($"Przystanek o kolejności #{dto.Order} już istnieje na tej trasie.");
            }

            if (dto.ArrivalSchedule > dto.DepartureSchedule)
            {
                throw new InvalidOperationException("Czas przyjazdu nie może być późniejszy niż czas odjazdu.");
            }

            var entity = _mapper.Map<StationRoute>(dto);
            entity.RouteId = routeId;

            await _context.StationRoutes.AddAsync(entity);
            await _context.SaveChangesAsync();

            var createdEntity = await _context.StationRoutes
                .Include(sr => sr.Station)
                .FirstOrDefaultAsync(sr => sr.StationRouteId == entity.StationRouteId);

            return _mapper.Map<StationRouteDto>(createdEntity ?? entity);
        }

        public async Task<bool> UpdateAsync(int id, StationRouteUpdateDto dto)
        {
            if (id <= 0 || dto == null) return false;

            var existingStationRoute = await _context.StationRoutes.FindAsync(id);
            if (existingStationRoute == null) return false;

            if (dto.Order <= 0)
            {
                throw new InvalidOperationException("Kolejność przystanku musi być większa od zera.");
            }
            if (existingStationRoute.Order != dto.Order)
            {
                bool orderConflict = await _context.StationRoutes
                    .AnyAsync(sr => sr.RouteId == existingStationRoute.RouteId && sr.Order == dto.Order && sr.StationRouteId != id);

                if (orderConflict)
                {
                    throw new InvalidOperationException($"Przystanek o kolejności #{dto.Order} już istnieje na tej trasie.");
                }
            }
            if (dto.ArrivalSchedule > dto.DepartureSchedule)
            {
                throw new InvalidOperationException("Czas przyjazdu nie może być późniejszy niż czas odjazdu.");
            }

            _mapper.Map(dto, existingStationRoute);
            _context.StationRoutes.Update(existingStationRoute);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0) return false;

            var stationRoute = await _context.StationRoutes.FindAsync(id);
            if (stationRoute == null) return false;

            // wystawione rezerwacje - zastanowić się?
            bool hasReservations = await _context.Reservations
                .AnyAsync(r => (r.StationRouteFromId == id || r.StationRouteToId == id) && r.State != "Cancelled");

            if (hasReservations)
            {
                throw new InvalidOperationException("Nie można usunąć przystanku, z/do którego istnieją aktywne rezerwacje.");
            }

            _context.StationRoutes.Remove(stationRoute);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
