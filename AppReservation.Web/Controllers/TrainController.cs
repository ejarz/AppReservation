using AppReservation.Services.DTO.Train;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
            try
            {
                var dtos = await _trainService.GetAllAsync();
                var model = _mapper.Map<IEnumerable<TrainViewModel>>(dtos);

                return View(model);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas ładowania listy pociągów.";
                return View(new List<TrainViewModel>());
            }
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator pociągu.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var dto = await _trainService.GetByIdAsync(id);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono wskazanego pociągu.";
                    return RedirectToAction(nameof(Index));
                }

                var model = _mapper.Map<TrainDetailsViewModel>(dto);
                return View(model);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas pobierania szczegółów pociągu.";
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new TrainCreateViewModel());
        }

        [Authorize(Roles = "Admin")]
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
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił nieoczekiwany błąd podczas zapisywania pociągu.");
                return View(model);
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator pociągu.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var dto = await _trainService.GetByIdAsync(id);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono pociągu do edycji.";
                    return RedirectToAction(nameof(Index));
                }

                var model = _mapper.Map<TrainUpdateViewModel>(dto);
                return View(model);
            }
            catch(Exception) {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas pobierania danych pociągu.";
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(string id, TrainUpdateViewModel model)
        {
            if (id != model.TrainId)
            {
                TempData["ErrorMessage"] = "Niezgodność identyfikatorów edytowanego pociągu.";
                return RedirectToAction(nameof(Index));
            }
            if (!ModelState.IsValid) return View(model);

            try
            {
                var dto = _mapper.Map<TrainCreateDto>(model);
                var updated = await _trainService.UpdateAsync(id, dto);

                if (!updated)
                {
                    TempData["ErrorMessage"] = "Wskazany pociąg nie istnieje lub został usunięty.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = "Dane pociągu zostały zaktualizowane.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił błąd podczas aktualizacji danych pociągu.");
                return View(model);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Nieprawidłowy identyfikator pociągu.";
                return RedirectToAction(nameof(Index));
            }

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
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd bazy danych podczas próby usunięcia pociągu.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
