using AppReservation.Services.DTO.PlkImport;
using AppReservation.Services.Interfaces;
using AppReservation.Services.Services;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppReservation.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PlkImportController : Controller
    {
        private readonly RouteSynchService _routeSynchService;
        private readonly ITrainService _trainService;
        private readonly IMapper _mapper;

        public PlkImportController(RouteSynchService routeSynchService, ITrainService trainService, IMapper mapper)
        {
            _routeSynchService = routeSynchService;
            _trainService = trainService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Import()
        {
            // Pobranie listy dostępnych pociągów z bazy danych
            var trains = await _trainService.GetAllAsync();
            // Utworzenie modelu widoku z listą rozwijaną
            var model = new PlkImportViewModel
            {
                AvailableTrains = trains.Select(t => new SelectListItem
                {
                    Value = t.TrainId,
                    Text = $"{t.TrainId} ({t.TrainFormationNum})"
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Import(PlkImportViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainsAsync(model);
                return View(model);
            }

            try
            {
                //Wywołuje zewn. synch. (trasa z API PLK -> mapowanie stacji -> bd z nowym id)
                int routeId = await _routeSynchService.SynchRouteFromPlkAsync(
                    model.TrainNum.Trim(),
                    model.RouteDate,
                    model.TrainId);

                TempData["SuccessMessage"] = $"Pomyślnie zaimportowano trasę dla pociągu {model.TrainNum}! Nowe ID trasy: {routeId}.";
                
                return RedirectToAction("Index", "Route");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Błąd podczas importu: {ex.Message}");
                await PopulateTrainsAsync(model);

                return View(model);
            }
        }
        
        // Pomocnicze: uzupełnienie o aktualną listę pociągów
        private async Task PopulateTrainsAsync(PlkImportViewModel model)
        {
            var trains = await _trainService.GetAllAsync();
            model.AvailableTrains = trains.Select(t => new SelectListItem
            {
                Value = t.TrainId,
                Text = $"{t.TrainId} ({t.TrainFormationNum})"
            }).ToList();
        }
    }
}
