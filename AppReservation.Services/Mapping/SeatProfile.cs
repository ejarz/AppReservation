using AppReservation.Model;
using AppReservation.Services.DTO.Seat;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Mapping
{
    public class SeatProfile : Profile
    {
        public SeatProfile() 
        {
            CreateMap<Seat, SeatDto>()
                .ForMember(dest => dest.CarNum, opt => opt.MapFrom(src => src.Car != null ? src.Car.CarNum : 0));
            CreateMap<Seat, SeatDetailsDto>();
            CreateMap<SeatCreateDto, Seat>()
                .ForMember(dest => dest.SeatId, opt => opt.Ignore())
                .ForMember(dest => dest.Car, opt => opt.Ignore())
                .ForMember(dest => dest.Reservations, opt => opt.Ignore());
            CreateMap<SeatUpdateDto, Seat>()
                .ForMember(dest => dest.SeatId, opt => opt.Ignore())
                .ForMember(dest => dest.CarId, opt => opt.Ignore())
                .ForMember(dest => dest.Car, opt => opt.Ignore())
                .ForMember(dest => dest.Reservations, opt => opt.Ignore());
        }
    }
}
