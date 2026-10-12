using AppReservation.DAL;
using AppReservation.Model;
using AppReservation.Services.DTO.Route;
using AppReservation.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace AppReservation.Services.Services
{
    /* Synchonizacja rozkładu z API PKP PLK, 
     * tworzenie trasy i stacji w bazie danych, 
     * parseowanie odpowiedzi z API, 
     * obsługa transakcji (nowa trasa)
     */
    public class RouteSynchService : IRouteSynchService
    {
        private readonly MyDbContext _context;
        private readonly IPlkApi _plkClient;

        public RouteSynchService(MyDbContext context, IPlkApi plkClient)
        {
            _context = context;
            _plkClient = plkClient;
        }

        public async Task<int> SynchRouteFromPlkAsync(string trainNum, DateTime routeDate, string trainId)
        {
            // Czy pociąg istnieje
            var train = await _context.Trains
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TrainId == trainId);

            if (train == null)
            {
                throw new InvalidOperationException($"Pociąg o Id '{trainId}' nie istnieje w bazie danych.");
            }

            // Pobranie rozkładu (surowy json) z API PKP PLK
            string? rawJson = await _plkClient.GetRawScheduleAsync(trainNum, routeDate);
            if (string.IsNullOrWhiteSpace(rawJson))
            {
                throw new InvalidOperationException($"Nie udało się pobrać danych rozkładowych z API plk dla pociągu {trainNum} w dniu {routeDate:yyyy-MM-dd}.");
            }

            // Pobranie słownika nazw stacji
            var stationNamesDict = await _plkClient.GetStationDictionaryAsync();

            // Parsowanie stacji (json) do listy stacji z uwzględnieniem nazw ze słownika
            var stops = ParsePlkJson(rawJson, trainNum, routeDate, stationNamesDict);
            if (stops == null || stops.Count < 2)
            {
                throw new InvalidOperationException($"Pobrany rozkład nie zawiera minimalnej liczby stacji (znaleziono: {stops?.Count ?? 0}) dla pociągu {trainNum}.");
            }

            // Pobranie stacji z bazy w jednym zapytaniu (optymalizacja)
            var distinctStationNames = stops
                .Select(s => s.StationName.Trim().ToLower())
                .Distinct()
                .ToList();

            var existingStations = await _context.Stations
                .Where(s => distinctStationNames.Contains(s.Name.ToLower()))
                .ToDictionaryAsync(s => s.Name.ToLower(), s => s);

            // Utworzenie nowej trasy w transakcji
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                //nowy rekord trasy
                var newRoute = new Route
                {
                    TrainId = trainId,
                    Date = routeDate
                };

                _context.Routes.Add(newRoute);
                await _context.SaveChangesAsync(); //tworzy klucz RouteId

                foreach (var stop in stops.OrderBy(s => s.Order))
                {
                    string normStationName = stop.StationName.Trim();
                    string key = normStationName.ToLower();

                    // Nie istnieje w bd -> tworzy
                    if (!existingStations.TryGetValue(key, out var station))
                    {
                        station = new Station { Name = normStationName };
                        _context.Stations.Add(station);
                        await _context.SaveChangesAsync();  // Pobranie wygenerowanego StationId
                        existingStations[key] = station;    // Dodanie do słownika
                    }

                    // Nowy rekord (stacja na trasie z kolejność i plan)
                    var stationRoute = new StationRoute
                    {
                        RouteId = newRoute.RouteId,
                        StationId = station.StationId,
                        Order = stop.Order,
                        ArrivalSchedule = stop.ArrivalSchedule ?? DateTime.MinValue,
                        DepartureSchedule = stop.DepartureSchedule ?? DateTime.MinValue
                    };

                    _context.StationRoutes.Add(stationRoute);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return newRoute.RouteId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Ręczne tworzenie trasy z listy stacji
        public async Task<int> CreateRouteWithStopsAsync(string trainId, DateTime routeDate,
            List<(int Order, string StationName, DateTime? Arrival, DateTime? Departure)> stops)
        {
            var train = await _context.Trains.FindAsync(trainId);
            if (train == null)
                throw new InvalidOperationException($"Pociąg o ID '{trainId}' nie istnieje.");

            var newRoute = new Route
            {
                TrainId = trainId,
                Date = routeDate
            };
            _context.Routes.Add(newRoute);
            await _context.SaveChangesAsync();

            var distinctNames = stops
                .Select(s => s.StationName.Trim().ToLower())
                .Distinct()
                .ToList();
            var existingStations = await _context.Stations
                .Where(s => distinctNames.Contains(s.Name.ToLower()))
                .ToDictionaryAsync(s => s.Name.ToLower(), s => s);

            foreach (var stop in stops.OrderBy(s => s.Order))
            {
                string normName = stop.StationName.Trim();
                string key = normName.ToLower();

                if (!existingStations.TryGetValue(key, out var station))
                {
                    station = new Station { Name = normName };
                    _context.Stations.Add(station);
                    await _context.SaveChangesAsync();
                    existingStations[key] = station;
                }

                var stationRoute = new StationRoute
                {
                    RouteId = newRoute.RouteId,
                    StationId = station.StationId,
                    Order = stop.Order,
                    ArrivalSchedule = stop.Arrival ?? DateTime.MinValue,
                    DepartureSchedule = stop.Departure ?? DateTime.MinValue
                };
                _context.StationRoutes.Add(stationRoute);
            }

            await _context.SaveChangesAsync();
            return newRoute.RouteId;
        }

        // Parsowanie odpowiedzi (json) z API PDP PLK + szuka trasy i podaje stacje
        private List<ParsedStopInfo> ParsePlkJson(string json, string trainNum, DateTime routeDate, Dictionary<long, string> stationNamesDict)
        {
            var result = new List<ParsedStopInfo>();

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // Czy jest tab. tras (nadrzędna)
            if (!root.TryGetProperty("routes", out var routesArray) || routesArray.ValueKind != JsonValueKind.Array)
            {
                return result;
            }

            string cleanSearchNum = trainNum.Trim();

            // Szukanie w tab. kursu o danym nr.
            foreach (var routeElement in routesArray.EnumerateArray())
            {
                string? nationalNum = null;
                if (routeElement.TryGetProperty("nationalNumber", out var natProp))
                {
                    nationalNum = natProp.GetString();
                }

                // Porównanie nr pociągu
                if (string.Equals(nationalNum?.Trim(), cleanSearchNum, StringComparison.OrdinalIgnoreCase))
                {
                    if (routeElement.TryGetProperty("stations", out var stationsArray) && stationsArray.ValueKind == JsonValueKind.Array)
                    {
                        // Ekstraktuje szczegóły stacji
                        ExtractStations(stationsArray, routeDate, stationNamesDict, result);
                    }
                    break; //kiedy znajdzie właściwy kurs
                }
            }

            return result;
        }

        // Ekstraktowanie listy stacji z tab. json
        private void ExtractStations(JsonElement stationsArray, DateTime routeDate, Dictionary<long, string> stationNamesDict, List<ParsedStopInfo> result)
        {
            var rawStops = new List<(int OrderNum, string StationName, DateTime? Arrival, DateTime? Departure)>();

            foreach (var stationItem in stationsArray.EnumerateArray())
            {
                string stationName = string.Empty;
                long stationId = 0;

                if (stationItem.TryGetProperty("stationId", out var sIdProp))
                {
                    stationId = sIdProp.GetInt64();
                }

                // Czy w słowniku API istnieje nazwa dla tego ID stacji
                if (stationId > 0 && stationNamesDict.TryGetValue(stationId, out var dictName))
                {
                    stationName = dictName;
                }
                // Odczytanie nazwy ze "stationName" lub "name"
                else if (stationItem.TryGetProperty("stationName", out var sNameProp) || stationItem.TryGetProperty("name", out sNameProp))
                {
                    stationName = sNameProp.GetString() ?? string.Empty;
                }

                // Jeśli nazwa nie została odnaleziona
                if (string.IsNullOrWhiteSpace(stationName))
                {
                    stationName = stationId > 0 ? $"Stacja {stationId}" : "Nieznana stacja";
                }

                // Odczytanie kolejności z planu z API
                int orderNumber = 0;
                if (stationItem.TryGetProperty("orderNumber", out var ordProp))
                {
                    orderNumber = ordProp.GetInt32();
                }

                // Parsowanie czasu
                DateTime? arrival = ParsePlkTime(stationItem, "arrivalTime", routeDate);
                DateTime? departure = ParsePlkTime(stationItem, "departureTime", routeDate);

                rawStops.Add((orderNumber, stationName, arrival, departure));
            }

            // Sortowanie stacji po orderNumber i nadanie numeracji: 1, 2...
            int seq = 1;
            foreach (var stop in rawStops.OrderBy(s => s.OrderNum))
            {
                result.Add(new ParsedStopInfo
                {
                    Order = seq++,
                    StationName = stop.StationName,
                    ArrivalSchedule = stop.Arrival,
                    DepartureSchedule = stop.Departure
                });
            }
        }

        // Parsowanie czasu json + Łączenie godziny "HH:mm:ss" z datą trasy routeDate
        private static DateTime? ParsePlkTime(JsonElement element, string propertyName, DateTime routeDate)
        {
            if (element.TryGetProperty(propertyName, out var prop) && prop.ValueKind == JsonValueKind.String)
            {
                string? timeStr = prop.GetString();

                //obsługuje HH:mm:ss
                if (TimeSpan.TryParse(timeStr, out var timeSpan))
                {
                    return routeDate.Date.Add(timeSpan);
                }

                //obsługuje pełny format (data + czas)
                if (DateTime.TryParse(timeStr, out var fullDate))
                {
                    return fullDate;
                }
            }
            return null;
        }

        // Pomicnicze: dto przechowujące początkowo sparsowane dane jednej stacji
        private class ParsedStopInfo
        {
            public int Order { get; set; }
            public string StationName { get; set; } = string.Empty;
            public DateTime? ArrivalSchedule { get; set; }
            public DateTime? DepartureSchedule { get; set; }
        }
    }
}