using System.ComponentModel.DataAnnotations;

namespace AppReservation.Web.ViewModels
{
    public class TrainViewModel
    {
        public string TrainId { get; set; } = string.Empty;
        public string TrainFormationNum { get; set; } = string.Empty;
        //pomocnicze:
        public string DisplayName => $"{TrainId} (Skład nr {TrainFormationNum})";
    }

    public class TrainCreateViewModel
    {
        [Required(ErrorMessage = "Id pociągu jest wymagane.")]
        [StringLength(20, ErrorMessage = "Id pociągu nie może przekraczać 20 znaków.")]
        public string TrainId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nr składu jest wymagany.")]
        public string TrainFormationNum { get; set; } = string.Empty;

        //lista id wybranych wagonów (z Checkboxów na UI)
        //public List<int> CarIds { get; set; } = new();
    }

    public class TrainUpdateViewModel
    {
        [Required]
        public string TrainId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nr składu jest wymagany.")]
        public string TrainFormationNum { get; set; } = string.Empty;
    }

    public class TrainDetailsViewModel
    {
        public string TrainId { get; set; } = string.Empty;
        public string TrainFormationNum { get; set; } = string.Empty;

        public List<CarViewModel> Cars { get; set; } = new();
        public List<RouteViewModel> Routes { get; set; } = new();
    }
}
