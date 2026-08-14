using System.ComponentModel.DataAnnotations;

namespace AppReservation.Web.ViewModels
{
    public class SeatViewModel
    {
        public int SeatId { get; set; }
        public int CarId { get; set; }
        public int CarNum { get; set; }

        public int SeatNum { get; set; }
        //pomocnicze
        public string DisplayName => $"Miejsce nr {SeatNum}";
    }

    public class SeatCreateViewModel
    {
        [Required(ErrorMessage = "Wagon jest wymagany.")]
        public int CarId { get; set; } 

        [Required(ErrorMessage = "Wagon jest wymagany.")]
        public int CarNum { get; set; }

        [Required(ErrorMessage = "Nr miejsca jest wymagane.")]
        [Range(1, 100, ErrorMessage = "Nr miejsca musi być z przedziału 1-100.")]
        public int SeatNum { get; set; }
    }

    public class SeatUpdateViewModel
    {
        [Required]
        public int SeatId { get; set; }

        [Required(ErrorMessage = "Nr miejsca jest wymaganr.")]
        [Range(1, 100, ErrorMessage = "Nr miejsca musi być z przedziału 1-100.")]
        public int SeatNum { get; set; }
    }

    public class SeatDetailsViewModel
    {
        public int SeatId { get; set; }
        public int SeatNum { get; set; }
        public CarViewModel? Car { get; set; }
        public List<ReservationViewModel> Reservations { get; set; } = new();
    }
}
