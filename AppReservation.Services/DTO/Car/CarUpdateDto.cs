using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.Car
{
    public class CarUpdateDto
    {
        public int CarNum { get; set; }
        public string TrainId { get; set; } = string.Empty;
    }
}
