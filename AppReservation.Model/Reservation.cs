using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Model
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        public int RouteId { get; set; }
        public int SeatId { get; set; }
        public int StationRouteFromId { get; set; }
        public int StationRouteToId { get; set; }
        public string State { get; set; } = string.Empty;

        public virtual Seat? Seat { get; set; }
        public virtual Route? Route { get; set; }
        public virtual StationRoute? StationRouteFrom { get; set; }
        public virtual StationRoute? StationRouteTo { get; set; }
    }
}
