using System.ComponentModel.DataAnnotations;

namespace AppReservation.Web.ViewModels
{
    public class StationRouteViewModel
    {
        public int StationRouteId { get; set; }
        public int RouteId { get; set; }
        public int StationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Order { get; set; }
        public DateTime ArrivalSchedule { get; set; }
        public DateTime DepartureSchedule { get; set; }
    }

    public class StationRouteCreateViewModel
    {
        [Required(ErrorMessage = "Wybór stacji jest wymagany.")]
        public int StationId { get; set; }

        [Range(1, 200, ErrorMessage = "Kolejność musi być wartością dodatnią.")]
        public int Order { get; set; }

        [Required(ErrorMessage = "Planowana godzina przyjazdu jest wymagana.")]
        public DateTime ArrivalSchedule { get; set; }

        [Required(ErrorMessage = "Planowana godzina odjazdu jest wymagana.")]
        public DateTime DepartureSchedule { get; set; }
    }

    public class StationRouteUpdateViewModel
    {
        [Required]
        public int StationRouteId { get; set; }
        public int RouteId { get; set; }

        [Range(1, 200, ErrorMessage = "Kolejność musi być wartością dodatnią.")]
        public int Order { get; set; }

        [Required(ErrorMessage = "Planowana godzina przyjazdu jest wymagana.")]
        public DateTime ArrivalSchedule { get; set; }

        [Required(ErrorMessage = "Planowana godzina odjazdu jest wymagana.")]
        public DateTime DepartureSchedule { get; set; }
    }

    public class StationRouteDetailsViewModel
    {
        public int StationRouteId { get; set; }
        public int RouteId { get; set; }
        public int Order { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime ArrivalSchedule { get; set; }
        public DateTime DepartureSchedule { get; set; }
        public StationViewModel? Station { get; set; }
    }
}
