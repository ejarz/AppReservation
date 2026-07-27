using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.StationRoute
{
    public class StationRouteUpdateDto
    {
        public int Order { get; set; }
        public DateTime ArrivalSchedule { get; set; }
        public DateTime DepartureSchedule { get; set; }
    }
}
