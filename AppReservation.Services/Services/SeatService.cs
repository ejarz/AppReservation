using AppReservation.DAL;
using AppReservation.Model;
using AppReservation.Services.DTO;
using AppReservation.Services.DTO.Seat;
using AppReservation.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Services
{
    public class SeatService : ISeatService
    {
        private readonly MyDbContext _context;
        private readonly IMapper _mapper;

        public SeatService(MyDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SeatDto>> GetAllAsync()
        {
            var seats = await _context.Seats
                .Include(s => s.Car)
                .OrderBy(s => s.CarId)
                .ThenBy(s => s.SeatNum)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<IEnumerable<SeatDto>>(seats);
        }

        public async Task<IEnumerable<SeatDto>> GetByCarIdAsync(int carId)
        {
            if (carId <= 0) return Enumerable.Empty<SeatDto>();

            var seats = await _context.Seats
                .Include(s => s.Car)
                .Where(s => s.CarId == carId)
                .OrderBy(s => s.SeatNum)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<IEnumerable<SeatDto>>(seats);
        }

        public async Task<SeatDetailsDto?> GetByIdAsync(int id)
        {
            if (id <= 0) return null;

            var seat = await _context.Seats
                .Include(s => s.Car)
                .Include(s => s.Reservations)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SeatId == id);

            if (seat == null) return null;

            return _mapper.Map<SeatDetailsDto>(seat);
        }

        public async Task<SeatDto> CreateAsync(SeatCreateDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "Dane miejsca nie mogą być puste.");
            }

            if (dto.SeatNum <= 0 || dto.SeatNum > 100)
            {
                throw new InvalidOperationException("Numer miejsca musi mieścić się w przedziale od 1 do 100.");
            }

            bool carExists = await _context.Cars.AnyAsync(c => c.CarId == dto.CarId);
            if (!carExists)
            {
                throw new InvalidOperationException($"Wagon o ID {dto.CarId} nie istnieje w bazie danych.");
            }

            bool seatNumberExists = await _context.Seats
                .AnyAsync(s => s.CarId == dto.CarId && s.SeatNum == dto.SeatNum);

            if (seatNumberExists)
            {
                throw new InvalidOperationException($"Miejsce nr {dto.SeatNum} już istnieje w wybranym wagonie.");
            }

            var entity = _mapper.Map<Seat>(dto);

            await _context.Seats.AddAsync(entity);
            await _context.SaveChangesAsync();

            var createdSeat = await _context.Seats
                .Include(s => s.Car)
                .FirstOrDefaultAsync(s => s.SeatId == entity.SeatId);

            return _mapper.Map<SeatDto>(createdSeat ?? entity);
        }

        public async Task<bool> UpdateAsync(int id, SeatUpdateDto dto)
        {
            if (id <= 0 || dto == null) return false;

            if (dto.SeatNum <= 0 || dto.SeatNum > 100)
            {
                throw new InvalidOperationException("Numer miejsca musi mieścić się w przedziale od 1 do 100.");
            }

            var existingSeat = await _context.Seats.FindAsync(id);
            if (existingSeat == null) return false;

            if (existingSeat.SeatNum != dto.SeatNum)
            {
                bool numberTaken = await _context.Seats
                    .AnyAsync(s => s.CarId == existingSeat.CarId && s.SeatNum == dto.SeatNum && s.SeatId != id);

                if (numberTaken)
                {
                    throw new InvalidOperationException($"Miejsce o numerze {dto.SeatNum} już istnieje w tym wagonie.");
                }
            }

            _mapper.Map(dto, existingSeat);
            _context.Seats.Update(existingSeat);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0) return false;

            var seat = await _context.Seats
                .Include(s => s.Reservations)
                .FirstOrDefaultAsync(s => s.SeatId == id);

            if (seat == null) return false;

            bool hasActiveReservations = seat.Reservations
                .Any(r => r.State != "Anulowana");
            if (hasActiveReservations)
            {
                throw new InvalidOperationException("Nie można usunąć miejsca, na które istnieją aktywne rezerwacje.");
            }

            _context.Seats.Remove(seat);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
