using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.DTO.Train
{
    public class TrainCreateDto
    {
        public string TrainId { get; set; } = string.Empty;

        public string TrainFormationNum { get; set; } = string.Empty;
        //public List<int> CarIds { get; set; } = new();
    }
}
