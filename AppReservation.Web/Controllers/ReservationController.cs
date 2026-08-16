using AppReservation.DAL;
using AppReservation.Services.DTO.Reservation;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AppReservation.Web.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly MyDbContext _context;
        private readonly IMapper _mapper;

        public ReservationController(IReservationService reservationService, MyDbContext context, IMapper mapper)
        {
            _reservationService = reservationService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var dtos = await _reservationService.GetAllAsync();
                var model = _mapper.Map<IEnumerable<ReservationViewModel>>(dtos);
                return View(model);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas ładowania listy rezerwacji.";
                return View(Enumerable.Empty<ReservationViewModel>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy id rezerwacji.";
                return RedirectToAction(nameof(Index));
            }

            var dto = await _reservationService.GetByIdAsync(id);
            if (dto == null)
            {
                TempData["ErrorMessage"] = "Nie znaleziono rezerwacji.";
                return RedirectToAction(nameof(Index));
            }

            var model = _mapper.Map<ReservationDetailsViewModel>(dto);
            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            var routes = await _context.Routes
                .Include(r => r.Train)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.RoutesList = routes.Select(r => new SelectListItem
            {
                Value = r.RouteId.ToString(),
                Text = $"Trasa #{r.RouteId} (Pociąg: {r.Train?.TrainFormationNum ?? r.TrainId.ToString()}, Odjazd: {r.Date:dd.MM.yyyy HH:mm})"
            }).ToList();

            return View(new ReservationCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReservationCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await ReloadRoutes();
                return View(model);
            }

            try
            {
                var dto = _mapper.Map<ReservationCreateDto>(model);
                await _reservationService.CreateAsync(dto);

                TempData["SuccessMessage"] = "Rezerwacja została pomyślnie utworzona.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await ReloadRoutes();
                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił błąd podczas zapisywania rezerwacji.");
                await ReloadRoutes();
                return View(model);
            }
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy id rezerwacji.";
                return RedirectToAction(nameof(Index));
            }

            var dto = await _reservationService.GetByIdAsync(id);
            if (dto == null)
            {
                TempData["ErrorMessage"] = "Nie znaleziono rezerwacji.";
                return RedirectToAction(nameof(Index));
            }

            var model = _mapper.Map<ReservationUpdateViewModel>(dto);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, ReservationUpdateViewModel model)
        {
            if (id != model.ReservationId)
            {
                TempData["ErrorMessage"] = "Niezgodność identyfikatorów rezerwacji.";
                return RedirectToAction(nameof(Index));
            }
            if (!ModelState.IsValid) return View(model);

            try
            {
                var updated = await _reservationService.UpdateStatusAsync(id, model.State);
                if (!updated)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono rezerwacji.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = "Status rezerwacji został pomyślnie zmieniony.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił błąd podczas zmiany statusu rezerwacji.");
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy id rezerwacji.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var cancelled = await _reservationService.CancelReservationAsync(id);
                if (!cancelled)
                {
                    TempData["ErrorMessage"] = "Nie udało się anulować rezerwacji.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Rezerwacja została anulowana.";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas anulowania rezerwacji.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Nieprawidłowy id rezerwacji.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var deleted = await _reservationService.DeleteAsync(id);
                if (!deleted)
                {
                    TempData["ErrorMessage"] = "Nie znaleziono rezerwacji do usunięcia.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Rezerwacja została całkowicie usunięta z bazy.";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas usuwania rezerwacji.";
            }

            return RedirectToAction(nameof(Index));
        }

        //Do list wybieranych
        [HttpGet]
        public async Task<IActionResult> GetRouteData(int routeId)
        {
            try
            {
                if (routeId <= 0) return Json(new { stations = new object[] { }, cars = new object[] { } });

                var route = await _context.Routes
                .Include(r => r.StationRoutes)
                    .ThenInclude(sr => sr.Station)
                .Include(r => r.Train)
                    .ThenInclude(t => t.Cars)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RouteId == routeId);

                if (route == null) return NotFound();

                var stations = route.StationRoutes
                    .OrderBy(sr => sr.Order)
                    .Select(sr => new
                    {
                        id = sr.StationRouteId,
                        name = $"#{sr.Order} {sr.Station?.Name ?? "Stacja #" + sr.StationId} (Odj: {sr.DepartureSchedule:HH:mm})"
                    });

                var cars = (route.Train?.Cars ?? Enumerable.Empty<AppReservation.Model.Car>())
                    .Select(c => new
                    {
                        id = c.CarId,
                        name = $"Wagon nr {c.CarNum} (ID: #{c.CarId})"
                    });

                return Json(new { stations, cars });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        //Do list wybieranych
        [HttpGet]
        [Route("Reservation/GetAvailableSeats")]
        public async Task<IActionResult> GetAvailableSeates(int carId, int routeId)
        {
            try
            {
                if (carId <= 0 || routeId <= 0)
                {
                    return Json(new List<object>());
                }

                //id dla zajętych
                var takenSeatIds = await _context.Reservations
                    .Where(r => r.RouteId == routeId && r.State != "Anulowana")
                    .Select(r => r.SeatId)
                    .ToListAsync();

                //pobranie miejsc z wagonu
                var seatsInCar = await _context.Seats
                    .Where(s => s.CarId == carId)
                    .OrderBy(s => s.SeatNum)
                    .ToListAsync();

                //wybranie tylko wolnych
                var availableSeats = seatsInCar
                    .Where(s => !takenSeatIds.Contains(s.SeatId))
                    .Select(s => new
                    {
                        id = s.SeatId,
                        name = $"Miejsce #{s.SeatNum} (ID: #{s.SeatId})"
                    })
                    .ToList();

                return Json(availableSeats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        public async Task ReloadRoutes()
        {
            var routes = await _context.Routes
                .Include(r => r.Train)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.RoutesList = routes.Select(r => new SelectListItem
            {
                Value = r.RouteId.ToString(),
                Text = $"Trasa #{r.RouteId} (Pociąg: {r.Train?.TrainFormationNum ?? r.TrainId.ToString()}, {r.Date:dd.MM.yyyy HH:mm})"
            }).ToList();
        }
    }
}
