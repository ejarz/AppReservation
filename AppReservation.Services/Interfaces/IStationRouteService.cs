using AppReservation.Services.DTO.StationRoute;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Interfaces
{
    public interface IStationRouteService
    {
        Task<IEnumerable<StationRouteDto>> GetByRouteIdAsync(int routeId);
        Task<StationRouteDetailsDto?> GetByIdAsync(int id);
        Task<StationRouteDto> CreateAsync(int routeId, StationRouteCreateDto dto);
        Task<bool> UpdateAsync(int id, StationRouteUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
