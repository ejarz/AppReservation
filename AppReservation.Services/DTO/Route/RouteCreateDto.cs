using System;
using System.Collections.Generic;
using System.Text;
using AppReservation.Services.DTO.StationRoute;

namespace AppReservation.Services.DTO.Route
{
    public class RouteCreateDto
    {
        public string TrainId { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public List<StationRouteCreateDto> StationRoutes { get; set; } = new();
    }
}
