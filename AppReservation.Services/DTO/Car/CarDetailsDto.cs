using AppReservation.Services.DTO.Seat;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.Car
{
    public class CarDetailsDto
    {
        public int CarId { get; set; }
        public int CarNum { get; set; }
        public string TrainId { get; set; } = string.Empty;
        //Może lepiej surowa encja zamiast dto?
        public List<SeatDto> Seats { get; set; } = new();
    }
}
