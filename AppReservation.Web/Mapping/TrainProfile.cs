using AppReservation.Services.DTO.Train;
using AppReservation.Web.ViewModels;
using AutoMapper;

namespace AppReservation.Web.Mapping
{
    public class TrainProfile : Profile
    {
        public TrainProfile() 
        {
            CreateMap<TrainDto, TrainViewModel>();
            CreateMap<TrainDetailsDto, TrainDetailsViewModel>();
            CreateMap<TrainCreateViewModel, TrainCreateDto>();
            CreateMap<TrainDto, TrainUpdateViewModel>();
            CreateMap<TrainDetailsDto, TrainUpdateViewModel>();
            CreateMap<TrainUpdateViewModel, TrainUpdateDto>();
        }
    }
}
