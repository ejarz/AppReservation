using AppReservation.DAL;
using AppReservation.Services.DTO.LongestFreeSeat;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace AppReservation.Web.Controllers
{
    public class LongestFreeSeatController : Controller
    {
        private readonly ILongestFreeSeatService _seatService;
        private readonly MyDbContext _context;
        private const string SessionCsvKey = "ImportedRouteCsv";

        public LongestFreeSeatController(ILongestFreeSeatService seatService, MyDbContext context)
        {
            _seatService = seatService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? routeId, string? fromStationName, string? toStationName)
        {
            var viewModel = new LongestFreeSeatViewModel
            {
                SelectedRouteId = routeId,
                FromStationName = fromStationName,
                ToStationName = toStationName
            };

            //try
            //{
            //    //Pobranie tras z bd + przypisane pociągi
            //    var routes = await _context.Routes
            //        .Include(r => r.Train)
            //        .AsNoTracking()
            //        .ToListAsync();

            //    //Przypisanie tras do widoku (lista wyboru)
            //    viewModel.AvailableRoutes = routes.Select(r => new SelectListItem
            //    {
            //        Value = r.RouteId.ToString(),
            //        Text = $"Kurs #{r.RouteId} (Pociąg: {r.TrainId})"
            //    }).ToList();

            //    //wywołanie algorytmu; wybrano -> ładuje stacje trasy
            //    if (routeId.HasValue)
            //    {
            //        var stations = await _context.StationRoutes
            //            .Where(sr => sr.RouteId == routeId.Value)
            //            .OrderBy(sr => sr.Order)
            //            .Include(sr => sr.Station)
            //            .AsNoTracking()
            //            .ToListAsync();

            //        viewModel.AvailableStations = stations
            //            .Where(s => s.Station != null)
            //            .Select(s => new SelectListItem
            //            {
            //                Value = s.Station!.Name,
            //                Text = $"{s.Order}. {s.Station.Name}"
            //            }).ToList();

            //        try
            //        {
            //            // WYwołanie algorytmu znalezienia nwm
            //            viewModel.Results = await _seatService.GetLongestFreeSeatAsync(
            //                routeId.Value,
            //                fromStationName,
            //                toStationName
            //                );
            //        }
            //        catch (InvalidOperationException ex)
            //        {
            //            ModelState.AddModelError("", ex.Message);
            //            viewModel.Results = new();
            //        }
            //        catch (Exception ex)
            //        {
            //            ModelState.AddModelError("", $"Wystąpił błąd podczas przetwarzania danych: {ex.Message}");
            //            viewModel.Results = new();
            //        }
            //    }

            //    return View(viewModel);
            //}
            //catch (Exception)
            //{
            //    TempData["ErrorMessage"] = "Wystąpił błąd podczas wyszukiwania najdłużej wolnych miejsc.";
            //    viewModel.Results = new();
            //    return View(viewModel);
            //}

            try
            {
                // Pobranie wszystkich unikalnych stacji do list wyboru "Od" i "Do"
                var allStations = await _context.Stations
                    .OrderBy(s => s.Name)
                    .AsNoTracking()
                    .ToListAsync();

                viewModel.AvailableStations = allStations.Select(s => new SelectListItem
                {
                    Value = s.Name,
                    Text = s.Name
                }).ToList();

                // Jeśli wybrano stację początkową i końcową -> szukamy tras obsługujących ten przejazd
                if (!string.IsNullOrWhiteSpace(fromStationName) && !string.IsNullOrWhiteSpace(toStationName))
                {
                    if (string.Equals(fromStationName, toStationName, StringComparison.OrdinalIgnoreCase))
                    {
                        ModelState.AddModelError("", "Stacja początkowa i końcowa nie mogą być takie same.");
                        viewModel.AvailableRoutes = new List<SelectListItem>();
                        return View(viewModel);
                    }

                    // Pobieramy trasy zawierające obie stacje
                    var candidateRoutes = await _context.Routes
                        .Include(r => r.Train)
                        .Include(r => r.StationRoutes)
                            .ThenInclude(sr => sr.Station)
                        .Where(r => r.StationRoutes.Any(sr => sr.Station!.Name == fromStationName) &&
                                    r.StationRoutes.Any(sr => sr.Station!.Name == toStationName))
                        .AsNoTracking()
                        .ToListAsync();

                    // Filtrujemy w pamięci kolejność przystanków (Order stacji pocz. < Order stacji koń.)
                    var matchingRoutes = candidateRoutes.Where(r =>
                    {
                        var fromSr = r.StationRoutes.First(sr => sr.Station!.Name == fromStationName);
                        var toSr = r.StationRoutes.First(sr => sr.Station!.Name == toStationName);
                        return fromSr.Order < toSr.Order;
                    }).ToList();

                    //viewModel.AvailableRoutes = matchingRoutes.Select(r => new SelectListItem
                    //{
                    //    Value = r.RouteId.ToString(),
                    //    Text = $"Kurs #{r.RouteId} (Pociąg: {r.TrainId}, Data: {r.Date:dd.MM.yyyy HH:mm})"
                    //}).ToList();

                    viewModel.AvailableRoutes = matchingRoutes.Select(r =>
                    {
                        var firstDeparture = r.StationRoutes
                            .OrderBy(sr => sr.Order)
                            .Select(sr => sr.DepartureSchedule)
                            .FirstOrDefault();

                        var effectiveDate = firstDeparture > DateTime.MinValue ? firstDeparture : r.Date;

                        return new SelectListItem
                        {
                            Value = r.RouteId.ToString(),
                            Text = $"Kurs #{r.RouteId} (Pociąg: {r.TrainId}, Data: {effectiveDate:dd.MM.yyyy HH:mm})"
                        };
                    }).ToList();

                    // Jeśli użytkownik zmienił stacje i wcześniej wybrane routeId nie pasuje już do nowych stacji -> reset wybóru trasy
                    if (routeId.HasValue && !matchingRoutes.Any(r => r.RouteId == routeId.Value))
                    {
                        routeId = null;
                        viewModel.SelectedRouteId = null;
                    }

                    //Jeśli wybrano pasującą trasę -> uruchamiamy algorytm nwm
                    if (routeId.HasValue)
                    {
                        try
                        {
                            viewModel.Results = await _seatService.GetLongestFreeSeatAsync(
                                routeId.Value,
                                fromStationName,
                                toStationName
                            );
                        }
                        catch (InvalidOperationException ex)
                        {
                            ModelState.AddModelError("", ex.Message);
                            viewModel.Results = new();
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("", $"Wystąpił błąd podczas przetwarzania danych: {ex.Message}");
                            viewModel.Results = new();
                        }
                    }
                }
                else
                {
                    viewModel.AvailableRoutes = new List<SelectListItem>();
                    viewModel.SelectedRouteId = null;
                }

                return View(viewModel);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas wyszukiwania tras i miejsc.";
                viewModel.Results = new();
                return View(viewModel);
            }
        }

        //Do eksportu danych do csv -> do późniejszego sprawdzenia importowania danych z csv 
        [HttpGet]
        [Authorize(Roles = "Admin, Użytkownik")]
        public async Task<IActionResult> ExportCsv(int? routeId)
        {
            if (!routeId.HasValue || routeId.Value <= 0)
            {
                TempData["ErrorMessage"] = "Wybierz trasę przed pobraniem pliku CSV.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Pobranie danych do eksportu
                var csvData = await _seatService.ExportDataToCsvAsync(routeId.Value);
                string fileName = $"kurs_{routeId.Value}_dane_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                // Zwraca Csv do pobrania
                return File(csvData, "text/csv; charset=utf-8", fileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Błąd podczas generowania pliku CSV: {ex.Message}";
                return RedirectToAction(nameof(Index), new { routeId });
            }
        }

        //Wczytanie danych z CSV
        [Authorize(Roles = "Admin, Użytkownik")]
        public IActionResult ResultCsv()
        {
            var model = new LongestFreeSeatViewModel();
            string? csvContent = HttpContext.Session.GetString(SessionCsvKey);

            // Jeśli jest już wgrany plik csv
            if (!string.IsNullOrWhiteSpace(csvContent))
            {
                try
                {
                    // Odczytanie i pasrsowanie danych z csv
                    using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));
                    var importedData = _seatService.ParseCsvData(stream);

                    // Lista stacji do wyboru w widoku
                    model.AvailableStations = CreateStationList(importedData);

                    // Obliczenie domyślnych wyników dla całej trasy
                    model.Results = _seatService.GetLongestFreeSeatFromImport(importedData, null, null);
                }
                catch (Exception)
                {
                    // Jeśli błąd, usuwa dane z sesji
                    HttpContext.Session.Remove(SessionCsvKey);
                }
            }

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Użytkownik")]
        public async Task<IActionResult> ResultCsv(LongestFreeSeatViewModel model)
        {
            // Nowy plik przesłany z dysku
            if (model.CsvFile != null && model.CsvFile.Length > 0)
            {
                using var reader = new StreamReader(model.CsvFile.OpenReadStream(), Encoding.UTF8);
                string fileContent = await reader.ReadToEndAsync();
                HttpContext.Session.SetString(SessionCsvKey, fileContent);
            }

            // Pobranie danych z sesji
            string? csvContent = HttpContext.Session.GetString(SessionCsvKey);

            if (string.IsNullOrWhiteSpace(csvContent))
            {
                ModelState.AddModelError("", "Brak wczytanego pliku CSV. Wybierz plik z dysku.");
                return View(model);
            }

            ImportedRouteDataDto? importedData = null;

            try
            {
                // Parsowanie danych z Csv do Dto
                using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));
                importedData = _seatService.ParseCsvData(stream);

                model.AvailableStations = CreateStationList(importedData, model.FromStationName, model.ToStationName);

                // Wywołanie algorytmu dla wybranych stacji
                model.Results = _seatService.GetLongestFreeSeatFromImport(
                    importedData,
                    model.FromStationName,
                    model.ToStationName
                );
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                model.Results = new();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Błąd {ex.Message}");
                model.Results = new();
            }

            return View(model);
        }

        //Wyczyszczenie wczytanego CSV
        [HttpPost]
        [Authorize(Roles = "Admin, Użytkownik")]
        public IActionResult ResetCsv()
        {
            HttpContext.Session.Remove("ImportedRouteCsv");
            // Przekierwoanie do pustego widoku
            return RedirectToAction(nameof(ResultCsv));
        }

        // Pomocnicze: tworzy listę opcji wyboru stacji z csv
        private static List<SelectListItem> CreateStationList(ImportedRouteDataDto data, string? from = null, string? to = null)
        {
            return data.Stations
                .Select(s => new SelectListItem
                {
                    Value = s.StationName,
                    Text = $"{s.Order}. {s.StationName}",
                    Selected = s.StationName == from || s.StationName == to
                }).ToList();
        }
    }
}
