using AppReservation.Services.Interfaces;
using AppReservation.Web.Models;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AppReservation.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRouteService _routeService;
        private readonly ITrainService _trainService;
        private readonly IMapper _mapper;

        public HomeController(IRouteService routeService, ITrainService trainService, IMapper mapper)
        {
            _routeService = routeService;
            _trainService = trainService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            // Pobranie nadchodzących tras i pociągów do wyświetlenia na stronie głównej / dashboardzie
            var routeDtos = await _routeService.GetAllAsync();
            var trainDtos = await _trainService.GetAllAsync();

            var viewModel = new HomeViewModel
            {
                ActiveRoutes = _mapper.Map<IEnumerable<RouteViewModel>>(routeDtos),
                Trains = _mapper.Map<IEnumerable<TrainViewModel>>(trainDtos)
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}