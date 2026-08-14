using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.Reservation
{
    public class ReservationCreateDto
    {
        public int RouteId { get; set; }
        public int SeatId { get; set; }
        public int CarNum { get; set; }
        public int StationRouteFromId { get; set; }
        public int StationRouteToId { get; set; }
    }
}
