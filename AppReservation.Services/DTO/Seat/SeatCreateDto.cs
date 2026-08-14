using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.Seat
{
    public class SeatCreateDto
    {
        public int CarId { get; set; }
        public int CarNum { get; set; }
        public int SeatNum { get; set; }
    }
}
