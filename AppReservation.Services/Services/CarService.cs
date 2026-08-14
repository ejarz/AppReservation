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
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CarId == id);

            if (car == null) return null;

            return _mapper.Map<CarDetailsDto>(car);
        }

        public async Task<CarDto> CreateAsync(CarCreateDto dto)
        {
            var car = _mapper.Map<Car>(dto);
            await _context.Cars.AddAsync(car);
            await _context.SaveChangesAsync();

            return _mapper.Map<CarDto>(car);
        }

        public async Task<bool> UpdateAsync(int id, CarUpdateDto dto)
        {
            var car = await _context.Cars.FindAsync(id);
            
            if (car == null)
            {
                return false;
            }

            _mapper.Map(dto, car);
            _context.Cars.Update(car);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            
            if (car == null)
            {
                return false;
            }

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
