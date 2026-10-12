using AppReservation.Services.DTO.Route;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppReservation.Web.Controllers
{
    public class RouteController : Controller
    {
        private readonly IRouteService _routeService;
        private readonly ITrainService _trainService;
        private readonly IMapper _mapper;

        public RouteController(IRouteService routeService, ITrainService trainService, IMapper mapper)
        {
            _routeService = routeService;
            _trainService = trainService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string? trainId, DateTime? departureDate)
        {
            try
            {
                var trains = await _trainService.GetAllAsync();
                ViewBag.Trains = trains.Select(t => new SelectListItem
                {
                    Value = t.TrainId,
                    Text = t.TrainId,
                    Selected = t.TrainId == trainId
                }).ToList();

                ViewBag.SelectedTrainId = trainId;
                ViewBag.SelectedDepartureDate = departureDate?.ToString("yyyy-MM-dd");

                var dtos = await _routeService.GetAllAsync();
                var routesQuery = dtos.AsEnumerable();

                if (!string.IsNullOrWhiteSpace(trainId))
                {
                    routesQuery = routesQuery.Where(r => string.Equals(r.TrainId, trainId, StringComparison.OrdinalIgnoreCase));
                }

                if (departureDate.HasValue)
                {
                    routesQuery = routesQuery.Where(r => r.Date.Date == departureDate.Value.Date);
                }

                var model = _mapper.Map<IEnumerable<RouteViewModel>>(routesQuery);
                return View(model);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas ładowania listy tras.";
                ViewBag.Trains = new List<SelectListItem>();

                return View(new List<RouteViewModel>());
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy id trasy.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var dto = await _routeService.GetByIdAsync(id);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono trasy.";
                    return RedirectToAction(nameof(Index));
                }

                var model = _mapper.Map<RouteDetailsViewModel>(dto);
                return View(model);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas pobierania szczegółów trasy.";
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new RouteCreateViewModel());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RouteCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<RouteCreateDto>(model);
                await _routeService.CreateAsync(dto);

                TempData["SuccessMessage"] = "Trasa została pomyślnie utworzona.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił nieoczekiwany błąd podczas zapisywania trasy.");
                return View(model);
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator trasy.";
                return RedirectToAction(nameof(Index));
            }

            var dto = await _routeService.GetByIdAsync(id);
            if (dto == null)
            {
                TempData["ErrorMessage"] = "Nie znaleziono trasy do edycji.";
                return RedirectToAction(nameof(Index));
            }

            var model = _mapper.Map<RouteUpdateViewModel>(dto);
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, RouteUpdateViewModel model)
        {
            if (id != model.RouteId)
            {
                TempData["ErrorMessage"] = "Niezgodność identyfikatorów edytowanej trasy.";
                return RedirectToAction(nameof(Index));
            }
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<RouteUpdateDto>(model);
                var updated = await _routeService.UpdateAsync(id, dto);

                if (!updated)
                {
                    TempData["ErrorMessage"] = "Wskazana trasa nie istnieje lub została usunięta.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = "Dane trasy zostały pomyślnie zaktualizowane.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił błąd podczas aktualizacji danych trasy.");
                return View(model);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator trasy.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var deleted = await _routeService.DeleteAsync(id);
                if (!deleted)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono trasy o podanym ID.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Trasa została pomyślnie usunięta.";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd bazy danych podczas próby usunięcia trasy.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
