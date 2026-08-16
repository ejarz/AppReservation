using AppReservation.Services.DTO.Station;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.StationRoute
{
    public class StationRouteDetailsDto
    {
        public int StationRouteId { get; set; }
        public int RouteId { get; set; }
        public int StationId { get; set; }
        public int Order { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime ArrivalSchedule { get; set; }
        public DateTime DepartureSchedule { get; set; }
        public StationDto? Station { get; set; }
    }
}
