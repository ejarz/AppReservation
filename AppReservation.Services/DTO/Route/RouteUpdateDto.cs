using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.Route
{
    public class RouteUpdateDto
    {
        public string TrainId { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }
}
