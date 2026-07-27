using System;
using System.Collections.Generic;
using System.Text;
using AppReservation.Services.DTO.StationRoute;

namespace AppReservation.Services.DTO.Station
{
    public class StationDetailsDto
    {
        public int StationId { get; set; }
        public string Name { get; set; } = string.Empty;
        //Może lepiej surowe StationRoute?
        public List<StationRouteDto> StationRoutes { get; set; } = new();
    }
}
