using AppReservation.Web.ViewModels;

namespace AppReservation.Web.ViewModels
{
    public class HomeViewModel
    {
        public IEnumerable<RouteViewModel> ActiveRoutes { get; set; } = new List<RouteViewModel>();
        public IEnumerable<TrainViewModel> Trains { get; set; } = new List<TrainViewModel>();
    }
}