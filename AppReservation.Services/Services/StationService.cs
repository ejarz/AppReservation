using AppReservation.DAL;
using AppReservation.Model;
using AppReservation.Services.DTO;
using AppReservation.Services.DTO.Station;
using AppReservation.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Services
{
    public class StationService : IStationService
    {
        private readonly MyDbContext _context;
        private readonly IMapper _mapper;

        public StationService(MyDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StationDto>> GetAllAsync()
        {
            var stations = await _context.Stations
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<IEnumerable<StationDto>>(stations);
        }

        public async Task<StationDetailsDto?> GetByIdAsync(int id)
        {
            if (id <= 0) return null;

            var station = await _context.Stations
                .Include(s => s.StationRoutes)
                    .ThenInclude(r => r.Route)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StationId == id);

            if (station == null) return null;

            return _mapper.Map<StationDetailsDto>(station);
        }

        public async Task<StationDto> CreateAsync(StationCreateDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "Dane stacji nie mogą być puste.");
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new InvalidOperationException("Nazwa stacji jest wymagana i nie może składać się wyłącznie z białych znaków.");
            }

            string cleanName = dto.Name.Trim();
            if (cleanName.Length < 2)
            {
                throw new InvalidOperationException("Nazwa stacji musi mieć co najmniej 2 znaki.");
            }
            if (cleanName.Length > 100)
            {
                throw new InvalidOperationException("Nazwa stacji nie może przekraczać 100 znaków.");
            }
            bool exists = await _context.Stations
                .AnyAsync(s => s.Name.ToLower() == dto.Name.Trim().ToLower());

            if (exists)
            {
                throw new InvalidOperationException($"Stacja o nazwie '{dto.Name}' już istnieje.");
            }

            var entity = _mapper.Map<Station>(dto);
            entity.Name = entity.Name.Trim(); //usunięcie białych znaków
            await _context.Stations.AddAsync(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<StationDto>(entity);
        }

        public async Task<bool> UpdateAsync(int id, StationUpdateDto dto)
        {
            if (id <= 0 || dto == null) return false;

            var existingStation = await _context.Stations.FindAsync(id);
            if (existingStation == null) return false;

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new InvalidOperationException("Nazwa stacji nie może być pusta.");
            }

            string cleanName = dto.Name.Trim();
            if (cleanName.Length < 2)
            {
                throw new InvalidOperationException("Nazwa stacji musi mieć co najmniej 2 znaki.");
            }
            if (cleanName.Length > 100)
            {
                throw new InvalidOperationException("Nazwa stacji nie może przekraczać 100 znaków.");
            }

            if (!string.Equals(existingStation.Name, dto.Name, StringComparison.OrdinalIgnoreCase))
            {
                bool nameTaken = await _context.Stations
                    .AnyAsync(s => s.StationId != id && s.Name.ToLower() == dto.Name.Trim().ToLower());

                if (nameTaken)
                {
                    throw new InvalidOperationException($"Stacja o nazwie '{dto.Name}' już istnieje.");
                }
            }

            _mapper.Map(dto, existingStation);
            existingStation.Name = existingStation.Name.Trim();
            _context.Stations.Update(existingStation);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0) return false;

            var station = await _context.Stations
                .Include(s => s.StationRoutes)
                .FirstOrDefaultAsync(s => s.StationId == id);

            if (station == null) return false;

            if (station.StationRoutes != null && station.StationRoutes.Any())
            {
                throw new InvalidOperationException("Nie można usunąć stacji, która jest przypisana do istniejących tras.");
            }

            _context.Stations.Remove(station);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
