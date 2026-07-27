using AppReservation.Services.DTO.Station;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Interfaces
{
    public interface IStationService
    {
        Task<IEnumerable<StationDto>> GetAllAsync();
        Task<StationDetailsDto?> GetByIdAsync(int id);
        Task<StationDto> CreateAsync(StationCreateDto dto);
        Task<bool> UpdateAsync(int id, StationUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
