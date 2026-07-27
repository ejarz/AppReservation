using AppReservation.Services.DTO.Reservation;
using AppReservation.Services.DTO.Train;
using System;
using System.Collections.Generic;
using System.Text;
using AppReservation.Services.DTO.StationRoute;

namespace AppReservation.Services.DTO.Route
{
    public class RouteDetailsDto
    {
        public int RouteId { get; set; }
        public DateTime Date { get; set; }
        public TrainDto? Train { get; set; }
        public List<StationRouteDto> StationRoutes { get; set; } = new();
        public List<ReservationDto> Reservations { get; set; } = new();
    }
}
