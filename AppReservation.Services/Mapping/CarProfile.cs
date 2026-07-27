using AppReservation.Model;
using AppReservation.Services.DTO.Car;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Mapping
{
    public class CarProfile : Profile
    {
        public CarProfile() 
        {
            CreateMap<Car, CarDto>();
            CreateMap<Car, CarDetailsDto>();
            CreateMap<CarCreateDto, Car>()
                .ForMember(dest => dest.CarId, opt => opt.Ignore())
                .ForMember(dest => dest.Train, opt => opt.Ignore())
                .ForMember(dest => dest.Seats, opt => opt.Ignore());
            CreateMap<CarUpdateDto, Car>()
                .ForMember(dest => dest.CarId, opt => opt.Ignore())
                .ForMember(dest => dest.Train, opt => opt.Ignore())
                .ForMember(dest => dest.Seats, opt => opt.Ignore());
        }
    }
}
