using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.StationRoute
{
    public class StationRouteDto
    {
        public int StationRouteId { get; set; }
        public int RouteId { get; set; }
        public int StationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Order { get; set; }
        public DateTime ArrivalSchedule { get; set; }
        public DateTime DepartureSchedule { get; set; }
    }
}
