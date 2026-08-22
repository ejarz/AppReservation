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
}
