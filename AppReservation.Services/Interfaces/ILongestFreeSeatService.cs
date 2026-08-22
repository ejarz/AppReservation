using AppReservation.Services.DTO.LongestFreeSeat;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Interfaces
{
    public interface ILongestFreeSeatService
    {
        Task<List<LongestFreeSeatDto>> GetLongestFreeSeatAsync(int RouteId, string? fromStationName, string? toStationName);
    }
}
