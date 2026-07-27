using AppReservation.Services.DTO.Station;
using AppReservation.Services.DTO.StationRoute;
using AppReservation.Web.ViewModels;
using AutoMapper;

namespace AppReservation.Web.Mapping
{
    public class StationProfile : Profile
    {
        public StationProfile() 
        {
            CreateMap<StationDto, StationViewModel>();
            CreateMap<StationRouteDto, StationRouteViewModel>();
            CreateMap<StationDetailsDto, StationDetailsViewModel>();
            CreateMap<StationCreateViewModel, StationCreateDto>();
            CreateMap<StationDto, StationUpdateViewModel>();
            CreateMap<StationDetailsDto, StationUpdateViewModel>();
            CreateMap<StationUpdateViewModel, StationUpdateDto>();
        }
    }
}
