using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.Route
{
    public class RouteDto
    {
        public int RouteId { get; set; }
        public string TrainId { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public DateTime ActualDepartureDate { get; set; }
    }
}
