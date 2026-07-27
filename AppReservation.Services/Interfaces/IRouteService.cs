using AppReservation.Services.DTO.Route;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Interfaces
{
    public interface IRouteService
    {
        Task<IEnumerable<RouteDto>> GetAllAsync();
        Task<IEnumerable<RouteDto>> SearchRoutesAsync(int fromStationId, int toStationId, DateTime date);
        Task<RouteDetailsDto?> GetByIdAsync(int id);
        Task<RouteDto> CreateAsync(RouteCreateDto dto);
        Task<bool> UpdateAsync(int id, RouteUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
