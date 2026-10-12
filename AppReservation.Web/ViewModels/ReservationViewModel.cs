using System.ComponentModel.DataAnnotations;


namespace AppReservation.Web.ViewModels
{
    public class ReservationViewModel
    {
        public int ReservationId { get; set; }
        public int RouteId { get; set; }
        public int? CarNum { get; set; }
        public int SeatId { get; set; }
        public int SeatNum { get; set; }
        public string State { get; set; } = string.Empty;
    }

    public class ReservationCreateViewModel
    {
        [Required(ErrorMessage = "Wybór trasy jest wymagany.")]
        public int RouteId { get; set; }

        [Display(Name = "Wagon")]
        public int? CarId { get; set; }

        [Required(ErrorMessage = "Wybór miejsca jest wymagany.")]
        public int SeatId { get; set; }

        [Required(ErrorMessage = "Stacja początkowa jest wymagana.")]
        public int StationRouteFromId { get; set; }

        [Required(ErrorMessage = "Stacja końcowa jest wymagana.")]
        public int StationRouteToId { get; set; }
    }

    public class ReservationUpdateViewModel
    {
        [Required]
        public int ReservationId { get; set; }

        [Required(ErrorMessage = "Stan rezerwacji jest wymagany.")]
        public string State { get; set; } = string.Empty;

        public int? CarId { get; set; }
        public int? SeatNum { get; set; }
    }

    public class ReservationDetailsViewModel
    {
        public int ReservationId { get; set; }
        public string State { get; set; } = string.Empty;

        public int RouteId { get; set; }
        public string? TrainId { get; set; }
        // public CarViewModel? CarId { get; set; }
        public int CarNum { get; set; }
        public int SeatNum { get; set; }
        public string FromStationName { get; set; } = string.Empty;
        public string ToStationName { get; set; } = string.Empty;
        //public SeatViewModel? Seat { get; set; }
        //public StationRouteViewModel? StationRouteFrom { get; set; }
        //public StationRouteViewModel? StationRouteTo { get; set; }
    }
}
