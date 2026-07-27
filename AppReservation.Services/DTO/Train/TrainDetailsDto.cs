using System;
using System.Collections.Generic;
using System.Text;
using AppReservation.Services.DTO.Car;
using AppReservation.Services.DTO.Route;

namespace AppReservation.Services.DTO.Train
{
    public class TrainDetailsDto
    {
        public string TrainId { get; set; } = string.Empty;
        public string TrainFormationNum { get; set; } = string.Empty;
        public List<CarDto> Cars { get; set; } = new();
        public List<RouteDto> Routes { get; set; } = new();
    }
}
