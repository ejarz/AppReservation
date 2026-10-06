using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.Reservation
{
    public class ReservationDto
    {
        public int ReservationId { get; set; }
        public int RouteId { get; set; }
        public int CarNum { get; set; }
        public int SeatId { get; set; }
        public int SeatNum { get; set; }
        public string State { get; set; } = string.Empty;
    }
}
