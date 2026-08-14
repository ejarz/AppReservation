using AppReservation.Services.DTO.StationRoute;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AppReservation.Web.Controllers
{
    public class StationRouteController : Controller
    {
        private readonly IStationRouteService _stationRouteService;
        private readonly IMapper _mapper;

        public StationRouteController(IStationRouteService stationRouteService, IMapper mapper)
        {
            _stationRouteService = stationRouteService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(int routeId)
        {
            if (routeId <= 0) return BadRequest();

            var dtos = await _stationRouteService.GetByRouteIdAsync(routeId);
            var model = _mapper.Map<IEnumerable<StationRouteViewModel>>(dtos);
            ViewBag.RouteId = routeId;

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var dto = await _stationRouteService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = _mapper.Map<StationRouteDetailsViewModel>(dto);

            return View(model);
        }

        public IActionResult Create(int routeId)
        {
            if (routeId <= 0) return BadRequest();

            ViewBag.RouteId = routeId;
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
            if (routeId <= 0) return BadRequest();
            if (!ModelState.IsValid)
            {
                ViewBag.RouteId = routeId;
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
                return View(model);
            }
        }

        public async Task<IActionResult> Update(int id)
        {
            var dto = await _stationRouteService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = _mapper.Map<StationRouteUpdateViewModel>(dto);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, StationRouteUpdateViewModel model)
        {
            if (id != model.StationRouteId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<StationRouteUpdateDto>(model);
                var updated = await _stationRouteService.UpdateAsync(id, dto);

                if (!updated) return NotFound();

                TempData["SuccessMessage"] = "Stacja została pomyślnie zaktualizowana.";

                return RedirectToAction(nameof(Index), new { routeId = model.RouteId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int routeId)
        {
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

            return RedirectToAction(nameof(Index), new { routeId });
        }
    }
}
