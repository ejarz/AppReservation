using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Model
{
    public class StationRoute
    {
        public int StationRouteId { get; set; }
        public int RouteId { get; set; }
        public int StationId { get; set; }
        public int Order { get; set; }
        public DateTime ArrivalSchedule { get; set; }
        public DateTime DepartureSchedule { get; set; }

        public virtual Route? Route { get; set; }
        public virtual Station? Station { get; set; }
        public virtual ICollection<Reservation> ReservationFrom { get; set; } = new List<Reservation>();
        public virtual ICollection<Reservation> ReservationTo { get; set; } = new List<Reservation>();
    }
}
