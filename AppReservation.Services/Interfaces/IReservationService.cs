using AppReservation.Services.DTO.Reservation;
using AppReservation.Services.DTO.Seat;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Interfaces
{
    public interface IReservationService
    {
        Task<IEnumerable<ReservationDto>> GetAllAsync();
        Task<ReservationDetailsDto?> GetByIdAsync(int id);
        Task<ReservationDto> CreateAsync(ReservationCreateDto dto);
        Task<bool> UpdateStatusAsync(int id, string newState);
        //Task<bool> CancelReservationAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
