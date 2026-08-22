using AppReservation.DAL;
using AppReservation.Services.Interfaces;
using AppReservation.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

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
    }
}
