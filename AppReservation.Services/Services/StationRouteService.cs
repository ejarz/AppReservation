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
            var routeExists = await _context.Routes.AnyAsync(r => r.RouteId == routeId);
            if (!routeExists)
            {
                throw new InvalidOperationException($"Trasa o ID {routeId} nie istnieje.");
            }

            bool stationAlreadyOnRoute = await _context.StationRoutes
                .AnyAsync(sr => sr.RouteId == routeId && sr.StationId == dto.StationId);

            if (stationAlreadyOnRoute)
            {
                throw new InvalidOperationException($"Stacja o ID {dto.StationId} znajduje się już na tej trasie.");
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
            var existingStationRoute = await _context.StationRoutes.FindAsync(id);
            if (existingStationRoute == null) return false;

            _mapper.Map(dto, existingStationRoute);
            _context.StationRoutes.Update(existingStationRoute);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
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
