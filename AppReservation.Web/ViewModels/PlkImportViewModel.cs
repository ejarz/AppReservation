using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace AppReservation.Web.ViewModels
{
    public class PlkImportViewModel
    {
        [Required(ErrorMessage = "Pole nr pociągu jest wymagane.")]
        [Display(Name = "Numer pociągu")]
        public string TrainNum { get; set; } = string.Empty;

        [Required(ErrorMessage = "Wybierz datę kursu.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data kursu")]
        public DateTime RouteDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Wybierz skład.")]
        [Display(Name = "Przypisany pociąg z bazy")]
        public string TrainId { get; set; } = string.Empty;

        public List<SelectListItem> AvailableTrains { get; set; } = new();
    }

    public class PlkImportResViewModel
    {
        public int RouteId { get; set; }
        public string TrainNum { get; set; } = string.Empty;
        public string TrainId { get; set; } = string.Empty;
        public DateTime RouteDate { get; set; }
        public int StationsCount { get; set; }
        public string StartStationName { get; set; } = string.Empty;
        public string EndStationName { get; set; } = string.Empty;
    }
}
