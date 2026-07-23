using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Model
{
    public class Route
    {
        public int RouteId { get; set; }
        public string TrainId { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        public virtual Train? Train { get; set; }
        public virtual ICollection<StationRoute> StationRoutes { get; set; } = new List<StationRoute>();
        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
