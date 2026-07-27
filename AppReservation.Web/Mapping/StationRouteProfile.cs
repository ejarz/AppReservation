using AppReservation.Services.DTO.StationRoute;
using AppReservation.Web.ViewModels;
using AutoMapper;

namespace AppReservation.Web.Mapping
{
    public class StationRouteProfile : Profile
    {
        public StationRouteProfile() 
        {
            CreateMap<StationRouteDto, StationRouteViewModel>();
            CreateMap<StationRouteCreateViewModel, StationRouteCreateDto>();
            CreateMap<StationRouteDto, StationRouteUpdateViewModel>();
            CreateMap<StationRouteDetailsDto, StationRouteUpdateViewModel>();
            CreateMap<StationRouteUpdateViewModel, StationRouteUpdateDto>();
            CreateMap<StationRouteDetailsDto, StationRouteDetailsViewModel>();
        }
    }
}
