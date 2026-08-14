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
                .Include(r => r.Seat)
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
                .Include(r => r.Seat)
                .Include(r => r.Route)
                .Include(r => r.StationRouteFrom)
                .Include(r => r.StationRouteTo)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.ReservationId == id);

            if (reservation == null) return null;

            return _mapper.Map<ReservationDetailsDto>(reservation);
        }

        public async Task<ReservationDto> CreateAsync(ReservationCreateDto dto)
        {
            bool isSeatTaken = await _context.Reservations
                .AnyAsync(r => r.RouteId == dto.RouteId
                            && r.SeatId == dto.SeatId
                            && r.State != "Anulowana");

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
            if (string.IsNullOrWhiteSpace(newState)) return false;

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return false;

            reservation.State = newState;
            _context.Reservations.Update(reservation);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CancelReservationAsync(int id)
        {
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

        public async Task<bool> DeleteAsync(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return false;

            _context.Reservations.Remove(reservation);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
