using AppReservation.Services.DTO.Reservation;
using System;
using System.Collections.Generic;
using System.Text;
using AppReservation.Services.DTO.Car;

namespace AppReservation.Services.DTO.Seat
{
    public class SeatDetailsDto
    {
        public int SeatId { get; set; }
        public int SeatNum { get; set; }
        //Może lepiej surowe encjie?
        public CarDto? Car { get; set; }
        public List<ReservationDto> Reservations { get; set; } = new();
    }
}
