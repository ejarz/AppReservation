using AppReservation.Model;
using AppReservation.Services.DTO.Reservation;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Mapping
{
    public class ReservationProfile : Profile
    {
        public ReservationProfile() 
        {
            CreateMap<Reservation, ReservationDto>()
                .ForMember(dest => dest.CarNum, opt => opt.MapFrom(src => src.Seat != null && src.Seat.Car != null ? src.Seat.Car.CarNum : 0))
                .ForMember(dest => dest.SeatNum, opt => opt.MapFrom(src => src.Seat != null ? src.Seat.SeatNum : 0));
            CreateMap<ReservationCreateDto, Reservation>()
                .ForMember(dest => dest.ReservationId, opt => opt.Ignore())
                .ForMember(dest => dest.Seat, opt => opt.Ignore())
                .ForMember(dest => dest.Route, opt => opt.Ignore())
                .ForMember(dest => dest.StationRouteFrom, opt => opt.Ignore())
                .ForMember(dest => dest.StationRouteTo, opt => opt.Ignore());
            CreateMap<ReservationUpdateDto, Reservation>()
                .ForMember(dest => dest.ReservationId, opt => opt.Ignore())
                .ForMember(dest => dest.RouteId, opt => opt.Ignore())
                .ForMember(dest => dest.StationRouteFromId, opt => opt.Ignore())
                .ForMember(dest => dest.StationRouteToId, opt => opt.Ignore())
                .ForMember(dest => dest.Seat, opt => opt.Ignore())
                .ForMember(dest => dest.Route, opt => opt.Ignore())
                .ForMember(dest => dest.StationRouteFrom, opt => opt.Ignore())
                .ForMember(dest => dest.StationRouteTo, opt => opt.Ignore())
                .ForMember(dest => dest.SeatId, opt => opt.Condition(src => src.SeatId.HasValue));
            
            CreateMap<Reservation, ReservationDetailsDto>()
                .ForMember(dest => dest.RouteId, opt => opt.MapFrom(src => src.RouteId))
                .ForMember(dest => dest.TrainId, opt => opt.MapFrom(src => src.Route != null ? src.Route.TrainId : null))
                .ForMember(dest => dest.CarNum, opt => opt.MapFrom(src => src.Seat != null && src.Seat.Car != null ? src.Seat.Car.CarNum : 0))
                .ForMember(dest => dest.SeatNum, opt => opt.MapFrom(src => src.Seat != null ? src.Seat.SeatNum : 0))
                .ForMember(dest => dest.FromStationName, opt => opt.MapFrom(src => src.StationRouteFrom != null && src.StationRouteFrom.Station != null ? src.StationRouteFrom.Station.Name : string.Empty))
                .ForMember(dest => dest.ToStationName, opt => opt.MapFrom(src => src.StationRouteTo != null && src.StationRouteTo.Station != null ? src.StationRouteTo.Station.Name : string.Empty));
        }
    }
}
