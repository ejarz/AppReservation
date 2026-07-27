using AppReservation.Services.DTO.Car;
using AppReservation.Services.DTO.Seat;
using AppReservation.Web.ViewModels;
using AutoMapper;

namespace AppReservation.Web.Mapping
{
    public class CarProfile : Profile
    {
        public CarProfile() 
        {
            CreateMap<CarDto, CarViewModel>();
            CreateMap<SeatDto, SeatViewModel>();
            CreateMap<CarDetailsDto, CarDetailsViewModel>();
            CreateMap<CarCreateViewModel, CarCreateDto>();
            CreateMap<CarDto, CarUpdateViewModel>();
            CreateMap<CarDetailsDto, CarUpdateViewModel>();
            CreateMap<CarUpdateViewModel, CarUpdateDto>();
        }
    }
}
