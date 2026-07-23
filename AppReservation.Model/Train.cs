using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Model
{
    public class Train
    {
        public string TrainId { get; set; } = string.Empty;
        //public string TrainName { get; set; } = string.Empty;
        public string TrainFormationNum { get; set; } = string.Empty;

        public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
        public virtual ICollection<Route> Routes { get; set; } = new List<Route>();
    }
}
