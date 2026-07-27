using AppReservation.Model;
using AppReservation.Services.DTO.Station;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Mapping
{
    public class StationProfile : Profile
    {
        public StationProfile() 
        {
            CreateMap<Station, StationDto>();
            CreateMap<Station, StationDetailsDto>();
            CreateMap<StationCreateDto, Station>()
                .ForMember(dest => dest.StationId, opt => opt.Ignore())
                .ForMember(dest => dest.StationRoutes, opt => opt.Ignore());
            CreateMap<StationUpdateDto, Station>()
                .ForMember(dest => dest.StationId, opt => opt.Ignore())
                .ForMember(dest => dest.StationRoutes, opt => opt.Ignore());
        }
    }
}
