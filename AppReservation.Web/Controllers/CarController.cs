using AppReservation.Services.DTO.Car;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AppReservation.Web.Controllers
{
    public class CarController : Controller
    {
        private readonly ICarService _carService;
        private readonly IMapper _mapper;

        public CarController(ICarService carService, IMapper mapper)
        {
            _carService = carService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var dtos = await _carService.GetAllAsync();
            var model = _mapper.Map<IEnumerable<CarViewModel>>(dtos);
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var dto = await _carService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = _mapper.Map<CarDetailsViewModel>(dto);
            return View(model);
        }

        public IActionResult Create()
        {
            return View(new CarCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<CarCreateDto>(model);
                await _carService.CreateAsync(dto);
                TempData["SuccessMessage"] = "Wagon został pomyślnie dodany.";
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
            var dto = await _carService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = _mapper.Map<CarUpdateViewModel>(dto);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, CarUpdateViewModel model)
        {
            if (id != model.CarId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<CarUpdateDto>(model);
                var updated = await _carService.UpdateAsync(id, dto);

                if (!updated) return NotFound();

                TempData["SuccessMessage"] = "Dane wagonu zostały zaktualizowane.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var deleted = await _carService.DeleteAsync(id);
                if (!deleted) return NotFound();

                TempData["SuccessMessage"] = "Wagon został usunięty.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
