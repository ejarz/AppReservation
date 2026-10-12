using AppReservation.DAL;
using AppReservation.Services.DTO.Reservation;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AppReservation.Web.Controllers
{
    [Authorize(Roles = "Admin")]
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

        public async Task<IActionResult> Index(int? routeId, int? carNum)
        {
            try
            {
                if (carNum.HasValue && carNum.Value <= 0)
                {
                    ModelState.AddModelError("carNum", "Numer wagonu musi być liczbą większą od zera.");
                }

                if (routeId.HasValue && routeId.Value <= 0)
                {
                    ModelState.AddModelError("routeId", "Identyfikator trasy musi być większy od zera.");
                }

                var routes = await _context.Routes
                    .Include(r => r.Train)
                    .AsNoTracking()
                    .ToListAsync();

                //Przypisanie tras do widoku (lista wyboru)
                ViewBag.RoutesList = routes.Select(r => new SelectListItem
                {
                    Value = r.RouteId.ToString(),
                    Text = $"Trasa #{r.RouteId} (Pociąg: {r.TrainId})",
                    Selected = routeId.HasValue && r.RouteId == routeId.Value
                }).ToList();

                // Przypisanie wybroru do widoku
                ViewBag.SelectedRouteId = routeId;
                ViewBag.SelectedCarNum = carNum;

                // Pobranie wszystkich rezerwacji
                var dtos = await _reservationService.GetAllAsync();
                var reservationsQuery = dtos.AsEnumerable();

                // Filtrowanie
                if (routeId.HasValue && routeId.Value > 0)
                {
                    reservationsQuery = reservationsQuery.Where(r => r.RouteId == routeId.Value);
                }

                if (carNum.HasValue && carNum.Value > 0)
                {
                    reservationsQuery = reservationsQuery.Where(r => r.CarNum == carNum.Value);
                }

                var model = _mapper.Map<IEnumerable<ReservationViewModel>>(reservationsQuery);
                return View(model);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas ładowania listy rezerwacji.";
                ViewBag.RoutesList = new List<SelectListItem>();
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
                Text = $"Trasa #{r.RouteId} (Pociąg: {r.TrainId}, Odjazd: {r.Date:dd.MM.yyyy HH:mm})"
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

        /*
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
        */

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

        //Do list wybieranych / rozwijanych
        [HttpGet]
        public async Task<IActionResult> GetRouteData(int routeId)
        {
            try
            {
                if (routeId <= 0) return Json(new { stations = new object[] { }, cars = new object[] { } });

                // Pobranie tras z powiązaniami
                var route = await _context.Routes
                .Include(r => r.StationRoutes)
                    .ThenInclude(sr => sr.Station)
                .Include(r => r.Train!)
                    .ThenInclude(t => t.Cars)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RouteId == routeId);

                if (route == null) return NotFound();

                // SOrtowanie stacji po kolejności
                var stations = route.StationRoutes
                    .OrderBy(sr => sr.Order)
                    .Select(sr => new
                    {
                        id = sr.StationRouteId,
                        name = $"{sr.Station?.Name ?? "Stacja"} (Odj: {sr.DepartureSchedule:HH:mm})"
                    });

                // Lista wagonów tego pociągu
                var cars = (route.Train?.Cars ?? Enumerable.Empty<AppReservation.Model.Car>())
                    .Select(c => new
                    {
                        id = c.CarId,
                        name = $"Wagon nr {c.CarNum}"
                    });

                return Json(new { stations, cars });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet]
        [Route("Reservation/GetAvailableSeats")]
        public async Task<IActionResult> GetAvailableSeats(int carId, int routeId, int? fromStationRouteId, int? toStationRouteId)
        {
            try
            {
                if (carId <= 0 || routeId <= 0)
                {
                    return Json(new List<object>());
                }

                // Pobiera wszystkie miejsca w wybranym wagonie
                var seatsInCar = await _context.Seats
                    .Where(s => s.CarId == carId)
                    .OrderBy(s => s.SeatNum)
                    .ToListAsync();

                //Wszystkie miejsca (podgląd), chyba że wybrane stacje początkowa i końcowa
                if (!fromStationRouteId.HasValue || !toStationRouteId.HasValue || fromStationRouteId <= 0 || toStationRouteId <= 0)
                {
                    var allSeats = seatsInCar.Select(s => new
                    {
                        id = s.SeatId,
                        name = $"Miejsce #{s.SeatNum} (ID: #{s.SeatId})"
                    }).ToList();

                    return Json(allSeats);
                }

                // Słownik, StationRouteId -> nr kolejności (Order) w trasie
                var stationOrders = await _context.StationRoutes
                    .Where(sr => sr.RouteId == routeId)
                    .ToDictionaryAsync(sr => sr.StationRouteId, sr => sr.Order);

                // Czy jest w słowniku, czy kolejność jest ok
                if (!stationOrders.TryGetValue(fromStationRouteId.Value, out int newFromOrder) ||
                    !stationOrders.TryGetValue(toStationRouteId.Value, out int newToOrder) ||
                    newFromOrder >= newToOrder)
                {
                    return Json(new List<object>());
                }

                // Pobranie rezerwacji dla trasy
                var activeReservations = await _context.Reservations
                    .Where(r => r.RouteId == routeId /* && r.State != "Anulowana" */)
                    .ToListAsync();

                //Które miejsca są zajęte w wybranym przedziale stacji
                var takenSeatIds = activeReservations
                    .Where(r =>
                    {
                        if (stationOrders.TryGetValue(r.StationRouteFromId, out int resFromOrder) &&
                            stationOrders.TryGetValue(r.StationRouteToId, out int resToOrder))
                        {
                            return (newFromOrder < resToOrder) && (resFromOrder < newToOrder);
                        }
                        return false;
                    })
                    .Select(r => r.SeatId)
                    .ToHashSet();

                // Lista dostępnych miejsc w wagonie, które nie są zajęte w wybranym przedziale stacji - odfiltrowanie miejsc, któe kolidują
                var availableSeats = seatsInCar
                    .Where(s => !takenSeatIds.Contains(s.SeatId))
                    .Select(s => new
                    {
                        id = s.SeatId,
                        name = $"Miejsce #{s.SeatNum}"
                    })
                    .ToList();

                return Json(availableSeats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        //Pomocnicza: ponowne załadowanie listy tras (widok)
        public async Task ReloadRoutes()
        {
            var routes = await _context.Routes
                .Include(r => r.Train)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.RoutesList = routes.Select(r => new SelectListItem
            {
                Value = r.RouteId.ToString(),
                Text = $"Trasa #{r.RouteId} (Pociąg: {r.TrainId}, Odjazd: {r.Date:dd.MM.yyyy HH:mm})"
            }).ToList();
        }
    }
}