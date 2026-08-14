using AppReservation.Services.DTO.Station;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AppReservation.Web.Controllers
{
    public class StationController : Controller
    {
        private readonly IStationService _stationService;
        private readonly IMapper _mapper;

        public StationController(IStationService stationService, IMapper mapper)
        {
            _stationService = stationService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var dtos = await _stationService.GetAllAsync();
            var model = _mapper.Map<IEnumerable<StationViewModel>>(dtos);

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var dto = await _stationService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = _mapper.Map<StationDetailsViewModel>(dto);

            return View(model);
        }

        public IActionResult Create()
        {
            return View(new StationCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StationCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<StationCreateDto>(model);
                await _stationService.CreateAsync(dto);

                TempData["SuccessMessage"] = "Stacja została pomyślnie utworzona.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View(model);
            }
        }

        public async Task<IActionResult> Update(int id)
        {
            var dto = await _stationService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = _mapper.Map<StationUpdateViewModel>(dto);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, StationUpdateViewModel model)
        {
            if (id != model.StationId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<StationUpdateDto>(model);
                var updated = await _stationService.UpdateAsync(id, dto);

                if (!updated) return NotFound();

                TempData["SuccessMessage"] = "Nazwa stacji została zaktualizowana.";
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
                var deleted = await _stationService.DeleteAsync(id);
                if (!deleted)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono stacji o podanym ID.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Stacja została pomyślnie usunięta.";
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
