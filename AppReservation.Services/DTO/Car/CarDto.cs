using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.Car
{
    public class CarDto
    {
        public int CarId { get; set; }
        public int CarNum { get; set; }
        public string TrainId { get; set; } = string.Empty;
    }
}
