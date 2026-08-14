using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.Seat
{
    public class SeatDto
    {
        public int SeatId { get; set; }
        public int CarId { get; set; }
        public int CarNum { get; set; }
        public int SeatNum { get; set; }
    }
}
