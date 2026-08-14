using AppReservation.Services.DTO.Seat;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppReservation.Web.Controllers
{
    public class SeatController : Controller
    {
        private readonly ISeatService _seatService;
        private readonly ICarService _carService;
        private readonly IMapper _mapper;

        public SeatController(ISeatService seatService, ICarService carService, IMapper mapper)
        {
            _seatService = seatService;
            _carService = carService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(int? carId)
        {
            IEnumerable<SeatDto> dtos;

            if (carId.HasValue && carId.Value > 0)
            {
                dtos = await _seatService.GetByCarIdAsync(carId.Value);
                ViewBag.CarId = carId.Value;
            }
            else
            {
                dtos = await _seatService.GetAllAsync();
            }

            var model = _mapper.Map<IEnumerable<SeatViewModel>>(dtos);
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var dto = await _seatService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = _mapper.Map<SeatDetailsViewModel>(dto);
            return View(model);
        }

        public async Task<IActionResult> Create(int? carId)
        {
            var cars = await _carService.GetAllAsync();
            ViewBag.CarsList = cars.Select(c => new SelectListItem
            {
                Value = c.CarId.ToString(),
                Text = $"Wagon nr {c.CarNum} (Pociąg: {c.TrainId})",
                Selected = carId.HasValue && c.CarId == carId.Value
            }).ToList();

            var model = new SeatCreateViewModel();
            if (carId.HasValue)
            {
                model.CarId = carId.Value;
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SeatCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var cars = await _carService.GetAllAsync();
                ViewBag.CarsList = cars.Select(c => new SelectListItem
                {
                    Value = c.CarId.ToString(),
                    Text = $"Wagon nr {c.CarNum} (Pociąg: {c.TrainId})",
                    Selected = c.CarId == model.CarId
                }).ToList();

                return View(model);
            }

            try
            {
                var dto = _mapper.Map<SeatCreateDto>(model);
                await _seatService.CreateAsync(dto);

                TempData["SuccessMessage"] = "Miejsce zostało pomyślnie dodane.";
                //return RedirectToAction(nameof(Index), new { carId = model.CarId }); Wyświetlenie miejsc dla wogonu, do którego dodano miejsce
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                var cars = await _carService.GetAllAsync();
                ViewBag.CarsList = new SelectList(cars, "CarId", "DisplayName", model.CarId);

                return View(model);
            }
        }

        public async Task<IActionResult> Update(int id)
        {
            var dto = await _seatService.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var model = _mapper.Map<SeatUpdateViewModel>(dto);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, SeatUpdateViewModel model)
        {
            if (id != model.SeatId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<SeatUpdateDto>(model);
                var updated = await _seatService.UpdateAsync(id, dto);

                if (!updated) return NotFound();

                TempData["SuccessMessage"] = "Dane miejsca zostały zaktualizowane.";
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
                var deleted = await _seatService.DeleteAsync(id);
                if (!deleted)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono miejsca o podanym ID.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Miejsce zostało usunięte.";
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
