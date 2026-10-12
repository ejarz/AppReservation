using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Interfaces
{
    public interface IRouteSynchService
    {
        Task<int> SynchRouteFromPlkAsync(string trainNum, DateTime routeDate, string trainId);
        Task<int> CreateRouteWithStopsAsync(string trainId, DateTime routeDate, List<(int Order, string StationName, DateTime? Arrival, DateTime? Departure)> stops);
    }
}
