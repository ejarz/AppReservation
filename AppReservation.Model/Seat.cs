using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Model
{
    public class Seat
    {
        public int SeatId { get; set; }
        public int CarId { get; set; }
        public int SeatNum { get; set; }

        public virtual Car? Car { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
