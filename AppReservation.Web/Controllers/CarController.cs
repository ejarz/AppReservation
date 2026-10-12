using AppReservation.Services.DTO.Car;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppReservation.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CarController : Controller
    {
        private readonly ICarService _carService;
        private readonly ITrainService _trainService;
        private readonly IMapper _mapper;

        public CarController(ICarService carService, ITrainService trainService, IMapper mapper)
        {
            _carService = carService;
            _trainService = trainService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(int? carNum, string? trainId)
        {
            try
            {
                if (carNum.HasValue && carNum.Value <= 0)
                {
                    ModelState.AddModelError("carNum", "Numer wagonu musi być liczbą większą od zera.");
                }

                // Pobranie pociągów do listy w filtrowaniu
                var trains = await _trainService.GetAllAsync();
                ViewBag.Trains = trains.Select(t => new SelectListItem
                {
                    Value = t.TrainId,
                    Text = t.TrainId,
                    Selected = t.TrainId == trainId
                }).ToList();

                // Obecna wartość z filtrów -> widok
                ViewBag.SelectedCarNum = carNum;
                ViewBag.SelectedTrainId = trainId;

                var dtos = await _carService.GetAllAsync();
                var carsQuery = dtos.AsEnumerable();

                //tylko gdy carNum przeszedł walidację
                if (carNum.HasValue && carNum.Value > 0)
                {
                    carsQuery = carsQuery.Where(c => c.CarNum == carNum.Value);
                }

                if (!string.IsNullOrWhiteSpace(trainId))
                {
                    carsQuery = carsQuery.Where(c => string.Equals(c.TrainId, trainId, StringComparison.OrdinalIgnoreCase));
                }

                var model = _mapper.Map<IEnumerable<CarViewModel>>(carsQuery);
                return View(model);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas ładowania listy wagonów.";
                ViewBag.Trains = new List<SelectListItem>();
                return View(new List<CarViewModel>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowe id wagonu.";
                return RedirectToAction(nameof(Index));
            }

            var dto = await _carService.GetByIdAsync(id);
            if (dto == null)
            {
                TempData["ErrorMessage"] = "Nie znaleziono wagonu.";
                return RedirectToAction(nameof(Index));
            }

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
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił błąd podczas dodawania wagonu. Spróbuj ponownie.");
                return View(model);
            }
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowe id wagonu.";
                return RedirectToAction(nameof(Index));
            }

            var dto = await _carService.GetByIdAsync(id);
            if (dto == null)
            {
                TempData["ErrorMessage"] = "Nie znaleziono wagonu.";
                return RedirectToAction(nameof(Index));
            }

            var model = _mapper.Map<CarUpdateViewModel>(dto);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, CarUpdateViewModel model)
        {
            if (id != model.CarId)
            {
                TempData["ErrorMessage"] = "Niezgodność identyfikatorów edytowanego wagonu.";
                return RedirectToAction(nameof(Index));
            }
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<CarUpdateDto>(model);
                var updated = await _carService.UpdateAsync(id, dto);

                if (!updated)
                {
                    TempData["ErrorMessage"] = "Wskazany wagon nie istnieje lub został usunięty.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = "Dane wagonu zostały zaktualizowane.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił błąd podczas zapisywania zmian wagonu.");
                return View(model);
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy id wagonu.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var deleted = await _carService.DeleteAsync(id);
                if (!deleted)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono wskazanego wagonu do usunięcia.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = "Wagon został usunięty.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Nie można usunąć wagonu z powodu błędu integralności danych.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
