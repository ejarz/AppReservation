using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.StationRoute
{
    public class StationRouteCreateDto
    {
        public int StationId { get; set; }
        public int Order { get; set; }
        public DateTime ArrivalSchedule { get; set; }
        public DateTime DepartureSchedule { get; set; }
    }
}
