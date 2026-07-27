using AppReservation.Model;
using AppReservation.Services.DTO.StationRoute;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Mapping
{
    public class StationRouteProfile : Profile
    {
        public StationRouteProfile() 
        {
            CreateMap<StationRoute, StationRouteDto>();
            CreateMap<StationRoute, StationRouteDetailsDto>();
            CreateMap<StationRouteCreateDto, StationRoute>()
                .ForMember(dest => dest.StationRouteId, opt => opt.Ignore())
                .ForMember(dest => dest.RouteId, opt => opt.Ignore())
                .ForMember(dest => dest.Route, opt => opt.Ignore())
                .ForMember(dest => dest.Station, opt => opt.Ignore())
                .ForMember(dest => dest.ReservationFrom, opt => opt.Ignore())
                .ForMember(dest => dest.ReservationTo, opt => opt.Ignore());
            CreateMap<StationRouteUpdateDto, StationRoute>()
                .ForMember(dest => dest.StationRouteId, opt => opt.Ignore())
                .ForMember(dest => dest.RouteId, opt => opt.Ignore())
                .ForMember(dest => dest.StationId, opt => opt.Ignore())
                .ForMember(dest => dest.Route, opt => opt.Ignore())
                .ForMember(dest => dest.Station, opt => opt.Ignore())
                .ForMember(dest => dest.ReservationFrom, opt => opt.Ignore())
                .ForMember(dest => dest.ReservationTo, opt => opt.Ignore());
        }
    }
}
