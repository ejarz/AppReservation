using AppReservation.Services.DTO.Station;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppReservation.Web.Controllers
{
    [Authorize(Roles = "Admin")]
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
            try
            {
                var dtos = await _stationService.GetAllAsync();
                var model = _mapper.Map<IEnumerable<StationViewModel>>(dtos);

                return View(model);
            }
            catch (Exception) 
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas ładowania listy stacji.";
                return View(new List<StationViewModel>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator stacji.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var dto = await _stationService.GetByIdAsync(id);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono wskazanej stacji.";
                    return RedirectToAction(nameof(Index));
                }

                var model = _mapper.Map<StationDetailsViewModel>(dto);
                return View(model);
            } 
            catch (Exception) 
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas pobierania szczegółów stacji.";
                return RedirectToAction(nameof(Index));
            }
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
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił nieoczekiwany błąd podczas zapisywania stacji.");
                return View(model);
            }
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator stacji.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var dto = await _stationService.GetByIdAsync(id);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono stacji do edycji.";
                    return RedirectToAction(nameof(Index));
                }

                var model = _mapper.Map<StationUpdateViewModel>(dto);

                return View(model);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas pobierania danych stacji.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, StationUpdateViewModel model)
        {
            if (id != model.StationId)
            {
                TempData["ErrorMessage"] = "Niezgodność identyfikatorów edytowanej stacji.";
                return RedirectToAction(nameof(Index));
            }
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<StationUpdateDto>(model);
                var updated = await _stationService.UpdateAsync(id, dto);

                if (!updated)
                {
                    TempData["ErrorMessage"] = "Wskazana stacja nie istnieje lub została usunięta.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = "Nazwa stacji została zaktualizowana.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił błąd podczas zapisywania zmian stacji.");
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator stacji.";
                return RedirectToAction(nameof(Index));
            }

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
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Nie można usunąć stacji, ponieważ jest powiązana z trasami lub rezerwacjami.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
