using System;
using System.Collections.Generic;
using System.Text;
using AppReservation.Services.DTO.Route;
using AppReservation.Services.DTO.Seat;
using AppReservation.Services.DTO.StationRoute;

namespace AppReservation.Services.DTO.Reservation
{
    public class ReservationDetailsDto
    {
        public int ReservationId { get; set; }
        public string State { get; set; } = string.Empty;
        public int CarNum { get; set; }
        //public int SeatId { get; set; }
        public int SeatNum { get; set; }
        public int RouteId { get; set; }
        public string? TrainId { get; set; }

        public string FromStationName { get; set; } = string.Empty;
        public string ToStationName { get; set; } = string.Empty;

        /*
        public RouteDto? Route { get; set; }
        public SeatDto? Seat { get; set; }
        public StationRouteDto? StationRouteFrom { get; set; }
        public StationRouteDto? StationRouteTo { get; set; }
        */
    }
}
