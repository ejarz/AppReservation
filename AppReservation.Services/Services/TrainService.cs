using AppReservation.DAL;
using AppReservation.Model;
using AppReservation.Services.DTO;
using AppReservation.Services.DTO.Train;
using AppReservation.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Services
{
    public class TrainService : ITrainService
    {
        private readonly MyDbContext _context;
        private readonly IMapper _mapper;

        public TrainService(MyDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainDto>> GetAllAsync()
        {
            var trains = await _context.Trains
                .Include(t => t.Cars)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<IEnumerable<TrainDto>>(trains);
        }

        public async Task<TrainDetailsDto?> GetByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;

            var train = await _context.Trains
                .Include(t => t.Cars)
                .Include(t => t.Routes)
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TrainId == id);

            if (train == null) return null;

            return _mapper.Map<TrainDetailsDto>(train);
        }

        public async Task<TrainDto> CreateAsync(TrainCreateDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "Dane pociągu nie mogą być puste.");
            }

            string cleanTrainId = dto.TrainId.Trim();
            if (cleanTrainId.Length < 2 || cleanTrainId.Length > 20)
            {
                throw new InvalidOperationException("Identyfikator pociągu musi mieć od 2 do 20 znaków.");
            }

            var entity = _mapper.Map<Train>(dto);

            if (string.IsNullOrWhiteSpace(entity.TrainId))
            {
                throw new ArgumentException("Id pociągu nie może być pusty.");
            }

            bool exists = await _context.Trains.AnyAsync(t => t.TrainId == entity.TrainId);
            if (exists)
            {
                throw new InvalidOperationException($"Pociąg o id '{entity.TrainId}' już istnieje.");
            }

            await _context.Trains.AddAsync(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<TrainDto>(entity);
        }

        public async Task<bool> UpdateAsync(string id, TrainCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(id)) return false;

            var existingTrain = await _context.Trains.FindAsync(id);
            if (existingTrain == null) return false;

            _mapper.Map(dto, existingTrain);
            existingTrain.TrainId = id; // no null
            _context.Trains.Update(existingTrain);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return false;

            var train = await _context.Trains
                .Include(t => t.Routes)
                .Include(t => t.Cars)
                .FirstOrDefaultAsync(t => t.TrainId == id);

            if (train == null) return false;

            if (train.Routes != null && train.Routes.Any())
            {
                throw new InvalidOperationException("Nie można usunąć pociągu, który jest przypisany do istniejących tras.");
            }

            if (train.Cars != null && train.Cars.Any())
            {
                throw new InvalidOperationException($"Nie można usunąć pociągu', ponieważ są do niego przypisane wagony. Najpierw usuń wagony tego składu.");
            }

            _context.Trains.Remove(train);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
