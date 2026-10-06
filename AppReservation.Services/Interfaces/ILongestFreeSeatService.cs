using AppReservation.Services.DTO.LongestFreeSeat;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Interfaces
{
    public interface ILongestFreeSeatService
    {
        Task<List<LongestFreeSeatDto>> GetLongestFreeSeatAsync(int RouteId, string? fromStationName, string? toStationName);
        Task<byte[]> ExportDataToCsvAsync(int routeId);
        ImportedRouteDataDto ParseCsvData(Stream csvStream);
        List<LongestFreeSeatDto> GetLongestFreeSeatFromImport(ImportedRouteDataDto data, string? fromStationName = null, string? toStationName = null);
    }
}
