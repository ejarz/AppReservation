using AppReservation.Services.DTO.LongestFreeSeat;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppReservation.Web.ViewModels
{
    public class LongestFreeSeatViewModel
    {
        public int? SelectedRouteId { get; set; }
        public string? FromStationName { get; set; }
        public string? ToStationName { get; set; }
        public List<SelectListItem> AvailableRoutes { get; set; } = new();
        public List<SelectListItem> AvailableStations { get; set; } = new();
        public List<LongestFreeSeatDto>? Results { get; set; }
        //Import:
        public IFormFile? CsvFile { get; set; } //plik przesłany przez użytkownika; Microsoft.AspNetCore.Http
        public bool HasImportedData => AvailableStations != null && AvailableStations.Any();
    }
}