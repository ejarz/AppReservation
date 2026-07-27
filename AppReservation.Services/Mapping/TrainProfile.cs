using AppReservation.Model;
using AppReservation.Services.DTO.Train;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Mapping
{
    public class TrainProfile : Profile
    {
        public TrainProfile() 
        {
            CreateMap<Train, TrainDto>();
            CreateMap<Train, TrainDetailsDto>();
            CreateMap<TrainCreateDto, Train>();
            CreateMap<TrainUpdateDto, Train>();
        }
    }
}
