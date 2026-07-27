using AppReservation.Services.DTO.Seat;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Interfaces
{
    public interface ISeatService
    {
        Task<IEnumerable<SeatDto>> GetAllAsync();
        Task<IEnumerable<SeatDto>> GetByCarIdAsync(int carId);
        Task<SeatDetailsDto?> GetByIdAsync(int id);
        Task<SeatDto> CreateAsync(SeatCreateDto dto);
        Task<bool> UpdateAsync(int id, SeatUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
