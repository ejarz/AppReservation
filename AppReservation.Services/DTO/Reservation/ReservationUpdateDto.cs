using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.Reservation
{
    public class ReservationUpdateDto
    {
        public string State { get; set; } = string.Empty;
        public int? SeatId { get; set; }
    }
}
