using AppReservation.DAL;
using AppReservation.Model;
using AppReservation.Services.DTO.Reservation;
using AppReservation.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Services
{
    public class ReservationService : IReservationService
    {
        private readonly MyDbContext _context;
        private readonly IMapper _mapper;

        public ReservationService(MyDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ReservationDto>> GetAllAsync()
        {
            var reservations = await _context.Reservations
                .Include(r => r.Seat!)
                    .ThenInclude(s => s.Car)
                .Include(r => r.Route)
                .Include(r => r.StationRouteFrom)
                .Include(r => r.StationRouteTo)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<IEnumerable<ReservationDto>>(reservations);
        }

        public async Task<ReservationDetailsDto?> GetByIdAsync(int id)
        {
            if (id <= 0) return null;

            var reservation = await _context.Reservations
                .Include(r => r.Seat!)
                    .ThenInclude(s => s.Car)
                .Include(r => r.Route!)
                    .ThenInclude(t => t.Train)
                .Include(r => r.StationRouteFrom!)
                    .ThenInclude(f => f.Station)
                .Include(r => r.StationRouteTo!)
                    .ThenInclude(t => t.Station)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.ReservationId == id);

            if (reservation == null) return null;

            return _mapper.Map<ReservationDetailsDto>(reservation);
        }

        public async Task<ReservationDto> CreateAsync(ReservationCreateDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "Dane rezerwacji nie mogą być puste.");
            }
            if (dto.RouteId <= 0 || dto.SeatId <= 0 || dto.StationRouteFromId <= 0 || dto.StationRouteToId <= 0)
            {
                throw new InvalidOperationException("Wszystkie pola formularza rezerwacji są wymagane.");
            }

            var route = await _context.Routes
                .Include(r => r.Train)
                .Include(r => r.StationRoutes)
                .FirstOrDefaultAsync(r => r.RouteId == dto.RouteId);
            if (route == null)
            {
                throw new InvalidOperationException("Wybrana trasa nie istnieje w systemie.");
            }

            if (dto.StationRouteFromId == dto.StationRouteToId)
            {
                throw new InvalidOperationException("Stacja początkowa i stacja końcowa nie mogą być takie same.");
            }

            var stationFrom = route.StationRoutes.FirstOrDefault(sr => sr.StationRouteId == dto.StationRouteFromId);
            var stationTo = route.StationRoutes.FirstOrDefault(sr => sr.StationRouteId == dto.StationRouteToId);

            if (stationFrom == null || stationTo == null)
            {
                throw new InvalidOperationException("Wybrane stacje nie należą do wyznaczonej trasy.");
            }

            if (stationFrom.Order >= stationTo.Order)
            {
                throw new InvalidOperationException("Stacja docelowa musi znajdować się za stacją początkową na trasie przejazdu.");
            }

            var seat = await _context.Seats
                .Include(s => s.Car)
                .FirstOrDefaultAsync(s => s.SeatId == dto.SeatId);

            if (seat == null)
            {
                throw new InvalidOperationException("Wybrane miejsce nie istnieje.");
            }

            if (route.TrainId != seat.Car?.TrainId)
            {
                throw new InvalidOperationException("Wybrane miejsce nie należy do pociągu wyznaczonego dla tej trasy.");
            }

            var existingReservations = await _context.Reservations
                .Include(r => r.StationRouteFrom)
                .Include(r => r.StationRouteTo)
                .Where(r => r.RouteId == dto.RouteId
                            && r.SeatId == dto.SeatId
                            && r.State != "Anulowana")
                .ToListAsync();

            int newFromOrder = stationFrom.Order;
            int newToOrder = stationTo.Order;

            bool isSeatTaken = existingReservations.Any(r =>
                r.StationRouteFrom != null &&
                r.StationRouteTo != null &&
                newFromOrder < r.StationRouteTo.Order &&
                r.StationRouteFrom.Order < newToOrder);

            if (isSeatTaken)
            {
                throw new InvalidOperationException("Wybrane miejsce jest już zarezerwowane dla tej trasy.");
            }

            var entity = _mapper.Map<Reservation>(dto);

            if (string.IsNullOrWhiteSpace(entity.State))
            {
                entity.State = "Oczekująca";
            }

            await _context.Reservations.AddAsync(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<ReservationDto>(entity);
        }

        public async Task<bool> UpdateStatusAsync(int id, string newState)
        {
            if (string.IsNullOrWhiteSpace(newState))
            {
                throw new InvalidOperationException("Podany stan rezerwacji jest nieprawidłowy.");
            }

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return false;

            reservation.State = newState;
            _context.Reservations.Update(reservation);
            await _context.SaveChangesAsync();

            return true;
        }

        /*
        public async Task<bool> CancelReservationAsync(int id)
        {
            if (id <= 0) return false;

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return false;

            if (reservation.State == "Anulowana")
            {
                return false;
            }

            reservation.State = "Anulowana";

            _context.Reservations.Update(reservation);
            await _context.SaveChangesAsync();

            return true;
        }
        */

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0) return false;

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return false;

            _context.Reservations.Remove(reservation);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
