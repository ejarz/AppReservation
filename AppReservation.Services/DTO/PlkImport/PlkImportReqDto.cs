using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.PlkImport
{
    public class PlkImportReqDto
    {
        public string TrainNum { get; set; } = string.Empty;
        public DateTime RouteDate { get; set; }
        public string TrainId { get; set; } = string.Empty;
    }
}
