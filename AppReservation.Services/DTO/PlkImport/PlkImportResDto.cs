using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.PlkImport
{
    public class PlkImportResDto
    {
        public int RouteId { get; set; }
        public string TrainNum { get; set; } = string.Empty;
        public string TrainId { get; set; } = string.Empty;
        public DateTime RouteDate { get; set; }
        public int StationsCount { get; set; }
        public string StartStationName { get; set; } = string.Empty;
        public string EndStationName { get; set; } = string.Empty;
    }
}
