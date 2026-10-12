using AppReservation.Services.DTO.StationRoute;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppReservation.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StationRouteController : Controller
    {
        private readonly IStationRouteService _stationRouteService;
        private readonly IStationService _stationService;
        private readonly IMapper _mapper;

        public StationRouteController(IStationRouteService stationRouteService, IStationService stationService, IMapper mapper)
        {
            _stationRouteService = stationRouteService;
            _stationService = stationService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(int routeId)
        {
            if (routeId <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator trasy.";
                return RedirectToAction("Index", "Route");
            }

            try
            {
                var dtos = await _stationRouteService.GetByRouteIdAsync(routeId);
                var model = _mapper.Map<IEnumerable<StationRouteViewModel>>(dtos);
                ViewBag.RouteId = routeId;

                return View(model);
            } 
            catch (Exception) 
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas ładowania przystanków trasy.";
                ViewBag.RouteId = routeId;
                return View(Enumerable.Empty<StationRouteViewModel>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator przystanku.";
                return RedirectToAction("Index", "Route");
            }

            try
            {
                var dto = await _stationRouteService.GetByIdAsync(id);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono wskazanego przystanku.";
                    return RedirectToAction("Index", "Route");
                }

                var model = _mapper.Map<StationRouteDetailsViewModel>(dto);

                return View(model);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas pobierania szczegółów przystanku.";
                return RedirectToAction("Index", "Route");
            }
        }

        public async Task<IActionResult> Create(int routeId)
        {
            if (routeId <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator trasy.";
                return RedirectToAction("Index", "Route");
            }

            ViewBag.RouteId = routeId;

            var stations = await _stationService.GetAllAsync();
            ViewBag.StationsList = stations.Select(s => new SelectListItem
            {
                Value = s.StationId.ToString(),
                Text = s.Name
            }).ToList();

            return View(new StationRouteCreateViewModel
            {
                ArrivalSchedule = DateTime.Now,
                DepartureSchedule = DateTime.Now.AddMinutes(5)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int routeId, StationRouteCreateViewModel model)
        {
            if (routeId <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator trasy.";
                return RedirectToAction("Index", "Route");
            }
            if (!ModelState.IsValid)
            {
                ViewBag.RouteId = routeId;
                var stations = await _stationService.GetAllAsync();
                ViewBag.StationsList = stations.Select(s => new SelectListItem
                {
                    Value = s.StationId.ToString(),
                    Text = s.Name,
                    Selected = s.StationId == model.StationId
                }).ToList();

                return View(model);
            }

            try
            {
                var dto = _mapper.Map<StationRouteCreateDto>(model);
                await _stationRouteService.CreateAsync(routeId, dto);

                TempData["SuccessMessage"] = "Stacja została pomyślnie dodana do trasy.";
                return RedirectToAction(nameof(Index), new { routeId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.RouteId = routeId;

                var stations = await _stationService.GetAllAsync();
                ViewBag.StationsList = stations.Select(s => new SelectListItem
                {
                    Value = s.StationId.ToString(),
                    Text = s.Name,
                    Selected = s.StationId == model.StationId
                }).ToList();

                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił nieoczekiwany błąd podczas dodawania stacji do trasy.");
                ViewBag.RouteId = routeId;

                var stations = await _stationService.GetAllAsync();
                ViewBag.StationsList = stations.Select(s => new SelectListItem
                {
                    Value = s.StationId.ToString(),
                    Text = s.Name,
                    Selected = s.StationId == model.StationId
                }).ToList();

                return View(model);
            }
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator przystanku.";
                return RedirectToAction("Index", "Route");
            }

            try
            {
                var dto = await _stationRouteService.GetByIdAsync(id);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono przystanku do edycji.";
                    return RedirectToAction("Index", "Route");
                }

                var model = _mapper.Map<StationRouteUpdateViewModel>(dto);
                return View(model);
            } catch (Exception) 
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas ładowania formularza edycji.";
                return RedirectToAction("Index", "Route");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, StationRouteUpdateViewModel model)
        {
            if (id != model.StationRouteId)
            {
                TempData["ErrorMessage"] = "Niezgodność identyfikatorów edytowanego przystanku.";
                return RedirectToAction(nameof(Index), new { routeId = model.RouteId });
            }
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<StationRouteUpdateDto>(model);
                var updated = await _stationRouteService.UpdateAsync(id, dto);

                if (!updated)
                {
                    TempData["ErrorMessage"] = "Wskazana stacja nie istnieje lub został usunięty.";
                    return RedirectToAction(nameof(Index), new { routeId = model.RouteId });
                }

                TempData["SuccessMessage"] = "Stacja została pomyślnie zaktualizowana.";

                return RedirectToAction(nameof(Index), new { routeId = model.RouteId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił błąd podczas zapisywania zmian przystanku.");
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int routeId)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator przystanku.";
                return RedirectToAction(nameof(Index), new { routeId });
            }

            try
            {
                var deleted = await _stationRouteService.DeleteAsync(id);
                if (!deleted)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono stacji o podanym ID.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Stacja została usunięta z trasy.";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd bazy danych podczas próby usunięcia przystanku.";
            }

            return RedirectToAction(nameof(Index), new { routeId });
        }
    }
}
