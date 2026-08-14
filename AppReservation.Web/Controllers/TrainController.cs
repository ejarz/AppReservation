using Microsoft.AspNetCore.Mvc;
using AppReservation.Services.DTO.Train;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;

namespace AppReservation.Web.Controllers
{
    public class TrainController : Controller
    {
        private readonly ITrainService _trainService;
        private readonly IMapper _mapper;

        public TrainController(ITrainService trainService, IMapper mapper)
        {
            _trainService = trainService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var dtos = await _trainService.GetAllAsync();
            var model = _mapper.Map<IEnumerable<TrainViewModel>>(dtos);

            return View(model);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();

            var dto = await _trainService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = _mapper.Map<TrainDetailsViewModel>(dto);

            return View(model);
        }

        public IActionResult Create()
        {
            return View(new TrainCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<TrainCreateDto>(model);
                await _trainService.CreateAsync(dto);

                TempData["SuccessMessage"] = $"Pociąg {model.TrainId} został dodany.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> Update(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();

            var dto = await _trainService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = _mapper.Map<TrainUpdateViewModel>(dto);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(string id, TrainUpdateViewModel model)
        {
            if (id != model.TrainId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<TrainCreateDto>(model);
                var updated = await _trainService.UpdateAsync(id, dto);

                if (!updated) return NotFound();

                TempData["SuccessMessage"] = "Dane pociągu zostały zaktualizowane.";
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
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var deleted = await _trainService.DeleteAsync(id);
                if (!deleted)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono pociągu o podanym ID.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Pociąg został usunięty.";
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
