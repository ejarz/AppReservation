using System.ComponentModel.DataAnnotations;

namespace AppReservation.Web.ViewModels
{
    public class RouteViewModel
    {
        public int RouteId { get; set; }
        public string TrainId { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public DateTime ActualDepartureDate { get; set; }
        //pomocnicze:
        public DateTime EffectiveDate => ActualDepartureDate > DateTime.MinValue ? ActualDepartureDate : Date;
        public string DisplayName => $"Trasa dla {TrainId} ({Date:dd.MM.yyyy HH:mm})";
    }

    public class RouteCreateViewModel
    {
        [Required(ErrorMessage = "Id pociągu jest wymagane.")]
        public string TrainId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Data trasy jest wymagana.")]
        public DateTime Date { get; set; } = DateTime.Now;
        public List<StationRouteCreateViewModel> StationRoutes { get; set; } = new();
    }

    public class RouteUpdateViewModel
    {
        [Required]
        public int RouteId { get; set; }

        [Required(ErrorMessage = "Id pociągu jest wymagane.")]
        public string TrainId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Data trasy jest wymagana.")]
        public DateTime Date { get; set; }
    }

    public class RouteDetailsViewModel
    {
        public int RouteId { get; set; }
        public DateTime Date { get; set; }
        public TrainViewModel? Train { get; set; }
        public List<StationRouteViewModel> StationRoutes { get; set; } = new();
        public List<ReservationViewModel> Reservations { get; set; } = new();
    }
}
