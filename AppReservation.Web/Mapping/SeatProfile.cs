using AppReservation.Services.DTO.Seat;
using AppReservation.Web.ViewModels;
using AutoMapper;

namespace AppReservation.Web.Mapping
{
    public class SeatProfile : Profile
    {
        public SeatProfile() 
        {
            CreateMap<SeatDto, SeatViewModel>();
            CreateMap<SeatDetailsDto, SeatDetailsViewModel>();
            CreateMap<SeatCreateViewModel, SeatCreateDto>();
            CreateMap<SeatDto, SeatUpdateViewModel>();
            CreateMap<SeatDetailsDto, SeatUpdateViewModel>();
            CreateMap<SeatUpdateViewModel, SeatUpdateDto>();
        }
    }
}
