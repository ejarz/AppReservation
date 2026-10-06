using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.LongestFreeSeat
{
    public class LongestFreeSeatDto
    {
        public int CarNum { get; set; }
        public int SeatNum { get; set; }
        public string FromStationName { get; set; } = string.Empty;
        public string ToStationName { get; set; } = string.Empty;
        public  int FreeStationCount { get; set; }

    }

    public class ImportedRouteDataDto
    {
        public List<ImportedStationDto> Stations { get; set; } = new();
        public List<ImportedSeatDto> Seats { get; set; } = new();
        public List<ImportedReservationDto> Reservations { get; set; } = new();
    }

    public class ImportedStationDto
    {
        public int RouteStationId { get; set; }
        public int Order { get; set; }
        public string StationName { get; set; } = string.Empty;
    }

    public class ImportedSeatDto
    {
        public int SeatId { get; set; }
        public int CarNum { get; set; }
        public int SeatNum { get; set; }
    }

    public class ImportedReservationDto
    {
        public int ReservationId { get; set; }
        public int SeatId { get; set; }
        public int FromRouteStationId { get; set; }
        public int ToRouteStationId { get; set; }
        public string State { get; set; } = string.Empty;
    }
}
