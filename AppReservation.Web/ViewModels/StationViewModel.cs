using System.ComponentModel.DataAnnotations;

namespace AppReservation.Web.ViewModels
{
    public class StationViewModel
    {
        public int StationId { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class StationCreateViewModel
    {
        [Required(ErrorMessage = "Nazwa stacji jest wymagana.")]
        [StringLength(40, MinimumLength = 2, ErrorMessage = "Nazwa stacji musi mieć od 2 do 40 znaków.")]
        public string Name { get; set; } = string.Empty;
    }

    public class StationUpdateViewModel
    {
        [Required]
        public int StationId { get; set; }

        [Required(ErrorMessage = "Nazwa stacji jest wymagana.")]
        [StringLength(40, MinimumLength = 2, ErrorMessage = "Nazwa stacji musi mieć od 2 do 40 znaków.")]
        public string Name { get; set; } = string.Empty;
    }

    public class StationDetailsViewModel
    {
        public int StationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<StationRouteViewModel> StationRoutes { get; set; } = new();
    }
}
