using AppReservation.Services.DTO.Route;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AppReservation.Web.Controllers
{
    public class RouteController : Controller
    {
        private readonly IRouteService _routeService;
        private readonly IMapper _mapper;

        public RouteController(IRouteService routeService, IMapper mapper)
        {
            _routeService = routeService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var dtos = await _routeService.GetAllAsync();
            var model = _mapper.Map<IEnumerable<RouteViewModel>>(dtos);
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var dto = await _routeService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = _mapper.Map<RouteDetailsViewModel>(dto);
            return View(model);
        }

        public IActionResult Create()
        {
            return View(new RouteCreateViewModel());
        }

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
        }

        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _routeService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = _mapper.Map<RouteUpdateViewModel>(dto);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RouteUpdateViewModel model)
        {
            if (id != model.RouteId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<RouteUpdateDto>(model);
                var updated = await _routeService.UpdateAsync(id, dto);

                if (!updated) return NotFound();

                TempData["SuccessMessage"] = "Dane trasy zostały pomyślnie zaktualizowane.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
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

            return RedirectToAction(nameof(Index));
        }
    }
}
