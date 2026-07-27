using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.Car
{
    public class CarCreateDto
    {
        public int CarNum { get; set; }
        public string TrainId { get; set; } = string.Empty;
    }
}
