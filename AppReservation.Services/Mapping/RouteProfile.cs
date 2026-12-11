using AppReservation.Model;
using AppReservation.Services.DTO.Route;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Mapping
{
    public class RouteProfile : Profile
    {
        public RouteProfile() 
        {
            CreateMap<Route, RouteDto>()
                .ForMember(dest => dest.ActualDepartureDate, opt => opt.MapFrom(src =>
                    src.StationRoutes != null && src.StationRoutes.Any()
                        ? src.StationRoutes
                            .OrderBy(sr => sr.Order)
                            .Select(sr => sr.DepartureSchedule)
                            .FirstOrDefault()
                        : src.Date));
            CreateMap<Route, RouteDetailsDto>()
                .ForMember(dest => dest.StationRoutes,
                    opt => opt.MapFrom(src => src.StationRoutes.OrderBy(sr => sr.Order)));
            CreateMap<RouteCreateDto, Route>()
                .ForMember(dest => dest.RouteId, opt => opt.Ignore())
                .ForMember(dest => dest.Train, opt => opt.Ignore())
                .ForMember(dest => dest.Reservations, opt => opt.Ignore());
            CreateMap<RouteUpdateDto, Route>()
                .ForMember(dest => dest.RouteId, opt => opt.Ignore())
                .ForMember(dest => dest.Train, opt => opt.Ignore())
                .ForMember(dest => dest.StationRoutes, opt => opt.Ignore())
                .ForMember(dest => dest.Reservations, opt => opt.Ignore());
        }
    }
}
