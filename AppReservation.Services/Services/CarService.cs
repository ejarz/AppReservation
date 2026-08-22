using AppReservation.DAL;
using AppReservation.Model;
using AppReservation.Services.DTO.Car;
using AppReservation.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Services
{
    public class CarService : ICarService
    {
        private readonly MyDbContext _context;
        private readonly IMapper _mapper;

        public CarService(MyDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CarDto>> GetAllAsync()
        {
            var cars = await _context.Cars
                .Include(c => c.Train)
                .AsNoTracking()
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<CarDto>>(cars);
        }

        public async Task<IEnumerable<CarDto>> GetByTrainIdAsync(string trainId)
        {
            if (string.IsNullOrWhiteSpace(trainId))
                return Enumerable.Empty<CarDto>();

            var cars = await _context.Cars
                .Where(c => c.TrainId == trainId)
                .AsNoTracking() 
                .ToListAsync();

            return _mapper.Map<IEnumerable<CarDto>>(cars);
        }

        public async Task<CarDetailsDto?> GetByIdAsync(int id)
        {
            if (id <= 0) return null;

            var car = await _context.Cars
                .Include(c =>c.Seats)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CarId == id);

            if (car == null) return null;

            return _mapper.Map<CarDetailsDto>(car);
        }

        public async Task<CarDto> CreateAsync(CarCreateDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "Dane wagonu nie mogą być puste");
            }

            if(dto.CarNum < 0)
            {
                throw new InvalidOperationException("Numer wagonu nie może być liczbą ujemną");
            }

            if (string.IsNullOrWhiteSpace(dto.TrainId))
            {
                throw new InvalidOperationException("Identyfikator pociągu nie może być pusty");
            }

            bool trainExists = await _context.Trains.AnyAsync(t => t.TrainId == dto.TrainId);
            if(!trainExists) 
            {
                throw new InvalidOperationException("Pociąg o podanym identyfikatorze nie istnieje");
            }

            bool carNumExistsInTrain = await _context.Cars
                .AnyAsync(c => c.TrainId == dto.TrainId && c.CarNum == dto.CarNum);
            if (carNumExistsInTrain)
            {
                throw new InvalidOperationException("Wagon o podanym numerze już istnieje w tym pociągu");
            }

            var car = _mapper.Map<Car>(dto);
            await _context.Cars.AddAsync(car);
            await _context.SaveChangesAsync();

            return _mapper.Map<CarDto>(car);
        }

        public async Task<bool> UpdateAsync(int id, CarUpdateDto dto)
        {
            if (id <= 0 || dto == null) return false;

            var car = await _context.Cars.FindAsync(id);
            
            if (car == null)
            {
                return false;
            }

            if (dto.CarNum <= 0)
            {
                throw new InvalidOperationException("Numer wagonu musi być większy od zera.");
            }

            if (string.IsNullOrWhiteSpace(dto.TrainId))
            {
                throw new InvalidOperationException("Id pociągu nie może być pusty.");
            }

            bool trainExists = await _context.Trains.AnyAsync(t => t.TrainId == dto.TrainId);
            if (!trainExists)
            {
                throw new InvalidOperationException($"Pociąg o id '{dto.TrainId}' nie istnieje w bazie danych.");
            }

            bool duplicateNumber = await _context.Cars
                .AnyAsync(c => c.TrainId == dto.TrainId && c.CarNum == dto.CarNum && c.CarId != id);
            if (duplicateNumber)
            {
                throw new InvalidOperationException("Inny wagon w pociągu posiada już numer {dto.CarNum}.");
            }

            _mapper.Map(dto, car);
            _context.Cars.Update(car);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0) return false;

            var car = await _context.Cars
                .Include(c => c.Seats)
                    .ThenInclude(s => s.Reservations)
                .FirstOrDefaultAsync(c => c.CarId == id);
            
            if (car == null)
            {
                return false;
            }

            bool hasActiveReservations = car.Seats.Any(s => s.Reservations.Any(r => r.State != "Cancelled"));
            if (hasActiveReservations)
            {
                throw new InvalidOperationException("Nie można usunąć wagonu, ponieważ na znajdujące się w nim miejsca istnieją aktywne rezerwacje.");
            }

            if (car.Seats.Any())
            {
                throw new InvalidOperationException($"Nie można usunąć wagonu, ponieważ ma przypisane miejsca. Najpierw usuń miejsca przypisane do tego wagonu.");
            }

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
