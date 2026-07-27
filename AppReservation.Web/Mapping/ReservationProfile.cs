using AppReservation.Services.DTO.Reservation;
using AppReservation.Web.ViewModels;
using AutoMapper;

namespace AppReservation.Web.Mapping
{
    public class ReservationProfile : Profile
    {
        public ReservationProfile() 
        {
            CreateMap<ReservationDto, ReservationViewModel>();
            CreateMap<ReservationCreateViewModel, ReservationCreateDto>();
            CreateMap<ReservationDto, ReservationUpdateViewModel>();
            CreateMap<ReservationDetailsDto, ReservationUpdateViewModel>();
            CreateMap<ReservationUpdateViewModel, ReservationUpdateDto>();
            CreateMap<ReservationDetailsDto, ReservationDetailsViewModel>();
        }
    }
}
