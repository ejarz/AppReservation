using AppReservation.Services.DTO.Route;
using AppReservation.Services.DTO.StationRoute;
using AppReservation.Services.DTO.Train;
using AppReservation.Web.ViewModels;
using AutoMapper;

namespace AppReservation.Web.Mapping
{
    public class RouteProfile : Profile
    {
        public RouteProfile() 
        {
            CreateMap<RouteDto, RouteViewModel>();
            CreateMap<TrainDto, TrainViewModel>();
            CreateMap<StationRouteCreateViewModel, StationRouteCreateDto>();
            CreateMap<RouteCreateViewModel, RouteCreateDto>();
            CreateMap<RouteDto, RouteUpdateViewModel>();
            CreateMap<RouteDetailsDto, RouteUpdateViewModel>();
            CreateMap<RouteUpdateViewModel, RouteUpdateDto>();
            CreateMap<RouteDetailsDto, RouteDetailsViewModel>();
        }
    }
}
