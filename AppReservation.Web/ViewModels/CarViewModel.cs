using System.ComponentModel.DataAnnotations;

namespace AppReservation.Web.ViewModels
{
    public class CarViewModel
    {
        public int CarId { get; set; }
        public int CarNum { get; set; }
        public string TrainId { get; set; } = string.Empty;

        //pomocnicze:
        public string DisplayName => $"Wagon nr {CarNum} (Pociąg: {TrainId})";
    }

    public class CarCreateViewModel
    {
        [Required(ErrorMessage = "Nr wagonu jest wymagany.")]
        [Range(1, 50, ErrorMessage = "Nr wagonu musi być z przedziału 1-50.")]
        public int CarNum { get; set; }

        [Required(ErrorMessage = "Id pociągu jest wymagane.")]
        public string TrainId { get; set; } = string.Empty;
    }

    public class CarUpdateViewModel
    {
        [Required]
        public int CarId { get; set; }

        [Required(ErrorMessage = "Nr wagonu jest wymagany.")]
        [Range(1, 50, ErrorMessage = "Nr wagonu musi być z przedziału 1-50.")]
        public int CarNum { get; set; }

        [Required(ErrorMessage = "Id pociągu jest wymagane.")]
        public string TrainId { get; set; } = string.Empty;
    }

    public class CarDetailsViewModel
    {
        public int CarId { get; set; }
        public int CarNum { get; set; }
        public string TrainId { get; set; } = string.Empty;
        public List<SeatViewModel> Seats { get; set; } = new();
    }
}
