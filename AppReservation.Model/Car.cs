using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Model
{
    public class Car
    {
        public int CarId { get; set; }
        public int CarNum {  get; set; }
        public string TrainId { get; set; } = string.Empty;

        public virtual Train? Train { get; set; }
        public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>();
    }
}
