using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Model
{
    public class Station
    {
        public int StationId { get; set; }
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<StationRoute> StationRoutes { get; set; } = new List<StationRoute>();
    }
}
