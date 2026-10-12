using AppReservation.Web.ViewModels;
using AutoMapper;
using AppReservation.Services.DTO.PlkImport;

namespace AppReservation.Web.Mapping

{
    public class PlkImportProfile : Profile
    {
        public PlkImportProfile()
        {
            CreateMap<PlkImportViewModel, PlkImportReqDto>();
            CreateMap<PlkImportResDto, PlkImportResViewModel>();
        }
    }
}
