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
            var existingRoute = await _context.Routes.FindAsync(id);
            if (existingRoute == null) return false;

            _mapper.Map(dto, existingRoute);
            _context.Routes.Update(existingRoute);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var route = await _context.Routes
                .Include(r => r.Reservations)
                .FirstOrDefaultAsync(r => r.RouteId == id);

            if (route == null) return false;

            // zostawić? do przemyślenia
            if (route.Reservations.Any(r => r.State != "Cancelled"))
            {
                throw new InvalidOperationException("Nie można usunąć trasy, na którą istnieją aktywne rezerwacje.");
            }

            _context.Routes.Remove(route);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
