using AppReservation.DAL;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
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

            try
            {
                var routes = await _context.Routes
                    .Include(r => r.Train)
                    .AsNoTracking()
                    .ToListAsync();

                viewModel.AvailableRoutes = routes.Select(r => new SelectListItem
                {
                    Value = r.RouteId.ToString(),
                    Text = $"Kurs #{r.RouteId} (Pociąg: {r.TrainId})"
                }).ToList();

                //wywołanie algorytmu
                if (routeId.HasValue)
                {
                    var stations = await _context.StationRoutes
                        .Where(sr => sr.RouteId == routeId.Value)
                        .OrderBy(sr => sr.Order)
                        .Include(sr => sr.Station)
                        .AsNoTracking()
                        .ToListAsync();

                    viewModel.AvailableStations = stations
                        .Where(s => s.Station != null)
                        .Select(s => new SelectListItem
                        {
                            Value = s.Station!.Name,
                            Text = $"{s.Order}. {s.Station.Name}"
                        }).ToList();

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

                return View(viewModel);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Wystąpił błąd podczas wyszukiwania najdłużej wolnych miejsc.";
                viewModel.Results = new();
                return View(viewModel);
            }
            
        }

        //Do eksportu danych do csv -> do późniejszego sprawdzenia importowania danych z csv 
        [HttpGet]
        public async Task<IActionResult> ExportCsv(int? routeId)
        {
            if (!routeId.HasValue || routeId.Value <= 0)
            {
                TempData["ErrorMessage"] = "Wybierz trasę przed pobraniem pliku CSV.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var csvData = await _seatService.ExportDataToCsvAsync(routeId.Value);
                string fileName = $"kurs_{routeId.Value}_dane_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                return File(csvData, "text/csv; charset=utf-8", fileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Błąd podczas generowania pliku CSV: {ex.Message}";
                return RedirectToAction(nameof(Index), new { routeId });
            }
        }

        //Import danych z csv
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> ImportCsv(LongestFreeSeatViewModel model)
        {
            const string sessionKey = "UploadedRouteCsv";

            // Nowy plik -> odczytanie + zapisz w sesji
            if (model.CsvFile != null && model.CsvFile.Length > 0)
            {
                using var reader = new StreamReader(model.CsvFile.OpenReadStream(), Encoding.UTF8);
                string fileContent = await reader.ReadToEndAsync();
                HttpContext.Session.SetString(sessionKey, fileContent);
            }

            //Pobranie treści z CSV z sesji
            string? csvContent = HttpContext.Session.GetString(sessionKey);

            if (string.IsNullOrWhiteSpace(csvContent))
            {
                ModelState.AddModelError("", "Brak wczytanego pliku CSV. Wybierz plik z dysku.");
                await ReAvailableRoutesAsync(model);
                return View("Index", model);
            }

            try
            {
                using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));
                var importedData = _seatService.ParseCsvData(stream);

                // Wypełnieniej listyę stacji
                model.AvailableStations = importedData.Stations
                    .Select(s => new SelectListItem
                    {
                        Value = s.StationName,
                        Text = $"{s.Order}. {s.StationName}",
                        Selected = s.StationName == model.FromStationName || s.StationName == model.ToStationName
                    }).ToList();

                // Obliczenie nwm w pamięci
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
                ModelState.AddModelError("", $"Błąd podczas przetwarzania: {ex.Message}");
                model.Results = new();
            }

            await ReAvailableRoutesAsync(model);
            return View("Index", model);
        }

        //Wyczyszczenie wczytanego CSV
        [HttpPost]
        public IActionResult ResetCsv()
        {
            HttpContext.Session.Remove("UploadedRouteCsv");
            return RedirectToAction(nameof(Index));
        }
  
        //pokaż ponownie listę tras
        private async Task ReAvailableRoutesAsync(LongestFreeSeatViewModel model)
        {
            var routes = await _context.Routes.Include(r => r.Train).AsNoTracking().ToListAsync();
            model.AvailableRoutes = routes.Select(r => new SelectListItem
            {
                Value = r.RouteId.ToString(),
                Text = $"Kurs #{r.RouteId} (Pociąg: {r.TrainId})"
            }).ToList();
        }
    }
}
