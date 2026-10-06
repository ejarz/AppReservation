using AppReservation.DAL;
using AppReservation.Services.DTO.LongestFreeSeat;
using AppReservation.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppReservation.Services.Services
{
    public class LongestFreeSeatService : ILongestFreeSeatService
    {
        private readonly MyDbContext _context;

        public LongestFreeSeatService(MyDbContext context)
        {
            _context = context;
        }

        public async Task<List<LongestFreeSeatDto>> GetLongestFreeSeatAsync(int routeId, string? fromStationName = null, string? toStationName = null)
        {
            if (routeId <= 0)
            {
                throw new InvalidOperationException("Nieprawidłowe id trasy.");
            }

            var routeStations = await _context.StationRoutes
                .Where(rs => rs.RouteId == routeId)
                .OrderBy(rs => rs.Order)
                .Include(rs => rs.Station)
                .AsNoTracking()
                .ToListAsync();

            if (routeStations.Count < 2 || routeStations == null)
            {
                throw new InvalidOperationException("Wybrana trasa nie posiada wystarczającej liczby stacji.");
            }

            int allSegments = routeStations.Count - 1;

            //od 0 do n-1
            var stationIndexById = routeStations
                .Select((s, index) => new { s.StationRouteId, Index = index })
                .ToDictionary(x => x.StationRouteId, x => x.Index);

            // zakres okna segmentów/odcinków
            int start = 0;
            int end = allSegments;

            if (!string.IsNullOrWhiteSpace(fromStationName))
            {
                var startStation = routeStations.FirstOrDefault(s =>
                    s.Station != null && string.Equals(s.Station.Name.Trim(), fromStationName.Trim(), StringComparison.OrdinalIgnoreCase));

                if (startStation == null)
                {
                    throw new InvalidOperationException($"Stacja początkowa nie istnieje na wybranej trasie.");
                }
                
                start = stationIndexById[startStation.StationRouteId];
            }

            if (!string.IsNullOrWhiteSpace(toStationName))
            {
                var endStation = routeStations.FirstOrDefault(s =>
                    s.Station != null && string.Equals(s.Station.Name.Trim(), toStationName.Trim(), StringComparison.OrdinalIgnoreCase));

                if (endStation == null)
                {
                    throw new InvalidOperationException($"Stacja końcowa '{toStationName}' nie istnieje na wybranej trasie.");
                }
                
                end = stationIndexById[endStation.StationRouteId];
            }

            //stacja końcowa przed lub taka sama jak początkowa
            if (start >= end)
            {
                throw new InvalidOperationException("Stacja końcowa musi znajdować się za stacją początkową.");
            }

            var route = await _context.Routes
                .Include(r => r.Train)
                    .ThenInclude(t => t.Cars)
                        .ThenInclude(c => c.Seats)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RouteId == routeId);

            if (route == null)
            {
                throw new InvalidOperationException("Wybrana trasa nie istnieje.");
            }
            if (route.Train == null || route.Train.Cars == null || !route.Train.Cars.Any())
            {
                throw new InvalidOperationException("Pociąg przypisany do tej trasy nie posiada wagonów.");
            }

            var reservations = await _context.Reservations
                .Where(r => r.RouteId == routeId && r.State != "Anulowana")
                .AsNoTracking()
                .ToListAsync();

            var reservationsBySeat = reservations
                .GroupBy(r => r.SeatId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var possibleLongestFreeList = new List<LongestFreeSeatDto>();

            // sprawdzenie każdego miejsca
            foreach (var car in route.Train.Cars.OrderBy(c => c.CarNum))
            {
                if (car.Seats == null) continue;

                foreach (var seat in car.Seats.OrderBy(s => s.SeatNum))
                {
                    // Tab, czy poszczególne odcinki trasy są zajęte czy wolne
                    bool[] isSegmentOccupied = new bool[allSegments];

                    if (reservationsBySeat.TryGetValue(seat.SeatId, out var seatReservations))
                    {
                        foreach (var res in seatReservations)
                        {
                            if (stationIndexById.TryGetValue(res.StationRouteFromId, out int fromIdx) &&
                                stationIndexById.TryGetValue(res.StationRouteToId, out int toIdx))
                            {
                                // jak rezerwacja -> blokuje odcinki od fromIdx do (toIdx - 1)
                                for (int seg = fromIdx; seg < toIdx && seg < allSegments; seg++)
                                {
                                    isSegmentOccupied[seg] = true;
                                }
                            }
                        }
                    }

                    // Szukanie spójnych ciągów w przedziale <start, end)
                    int currentLength = 0;
                    int startSegmentIdx = -1;

                    for (int seg = start; seg < end; seg++)
                    {
                        if (!isSegmentOccupied[seg])
                        {
                            if (currentLength == 0)
                            {
                                startSegmentIdx = seg;
                            }
                            currentLength++;
                        }
                        else
                        {
                            if (currentLength > 0 && startSegmentIdx >= 0)
                            {
                                possibleLongestFreeList.Add(new LongestFreeSeatDto
                                {
                                    CarNum = car.CarNum,
                                    SeatNum = seat.SeatNum,
                                    FromStationName = routeStations[startSegmentIdx].Station?.Name ?? string.Empty,
                                    ToStationName = routeStations[startSegmentIdx + currentLength].Station?.Name ?? string.Empty,
                                    FreeStationCount = currentLength
                                });

                                currentLength = 0;
                                startSegmentIdx = -1;
                            }
                        }
                    }

                    // Gdy wolny ciąg dochodzi do samego końca wybranego segmentu
                    if (currentLength > 0 && startSegmentIdx >= 0)
                    {
                        possibleLongestFreeList.Add(new LongestFreeSeatDto
                        {
                            CarNum = car.CarNum,
                            SeatNum = seat.SeatNum,
                            FromStationName = routeStations[startSegmentIdx].Station?.Name ?? string.Empty,
                            ToStationName = routeStations[startSegmentIdx + currentLength].Station?.Name ?? string.Empty,
                            FreeStationCount = currentLength
                        });
                    }
                }
            }

            if (!possibleLongestFreeList.Any()) return new List<LongestFreeSeatDto>();

            int maxFreeSegments = possibleLongestFreeList.Max(x => x.FreeStationCount);
            return possibleLongestFreeList.Where(x => x.FreeStationCount == maxFreeSegments).ToList();
        }

        //Do eksportu danych do csv -> do późniejszego sprawdzenia importowania danych z csv 
        public async Task<byte[]> ExportDataToCsvAsync(int routeId)
        {
            var route = await _context.Routes
                .Include(r => r.Train)
                    .ThenInclude(t => t.Cars)
                        .ThenInclude(c => c.Seats)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RouteId == routeId);

            if (route == null)
                throw new InvalidOperationException("Wybrana trasa nie istnieje.");

            var routeStations = await _context.StationRoutes
                .Where(rs => rs.RouteId == routeId)
                .OrderBy(rs => rs.Order)
                .Include(rs => rs.Station)
                .AsNoTracking()
                .ToListAsync();

            var reservations = await _context.Reservations
                .Where(r => r.RouteId == routeId && r.State != "Anulowana")
                .AsNoTracking()
                .ToListAsync();

            var sb = new StringBuilder();

            // Stacje (wdł. ich kolejności)
            sb.AppendLine("=== STACJE TRASY ===");
            sb.AppendLine("RouteStationId;Kolejnosc;NazwaStacji");
            foreach (var st in routeStations)
            {
                sb.AppendLine($"{st.StationRouteId};{st.Order};\"{st.Station?.Name}\"");
            }

            // Miejsca w pociągu
            sb.AppendLine();
            sb.AppendLine("=== MIEJSCA W POCIAGU ===");
            sb.AppendLine("SeatId;NrWagonu;NrMiejsca");
            if (route.Train?.Cars != null)
            {
                foreach (var car in route.Train.Cars.OrderBy(c => c.CarNum))
                {
                    if (car.Seats == null) continue;
                    foreach (var seat in car.Seats.OrderBy(s => s.SeatNum))
                    {
                        sb.AppendLine($"{seat.SeatId};{car.CarNum};{seat.SeatNum}");
                    }
                }
            }

            //Rezerwacje
            sb.AppendLine();
            sb.AppendLine("=== REZERWACJE ===");
            sb.AppendLine("ReservationId;SeatId;FromRouteStationId;ToRouteStationId;Status");
            foreach (var res in reservations)
            {
                sb.AppendLine($"{res.ReservationId};{res.SeatId};{res.StationRouteFromId};{res.StationRouteToId};\"{res.State}\"");
            }

            // UTF-8 z BOM, bo polskie znaki
            return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        }

        //Parsowanie danych z pliku CSV do obiektu ImportedRouteDataDto
        public ImportedRouteDataDto ParseCsvData(Stream csvStream)
        {
            var result = new ImportedRouteDataDto();
            using var reader = new StreamReader(csvStream, Encoding.UTF8);

            string? line;
            string currentSection = string.Empty;

            while ((line = reader.ReadLine()) != null)
            {
                line = line.Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                if (line.StartsWith("="))
                {
                    currentSection = line;
                    continue;
                }

                //Pominięcie wierszy z nagłówkami
                if (line.StartsWith("RouteStationId") || line.StartsWith("SeatId") || line.StartsWith("ReservationId"))
                    continue;

                var parts = line.Split(';');
                if (currentSection.Contains("= STACJE TRASY =") && parts.Length >= 3)
                {
                    if (int.TryParse(parts[0], out int id) && int.TryParse(parts[1], out int order))
                    {
                        result.Stations.Add(new ImportedStationDto
                        {
                            RouteStationId = id,
                            Order = order,
                            StationName = parts[2].Trim('\"', ' ')
                        });
                    }
                }
                else if (currentSection.Contains("= MIEJSCA W POCIAGU =") && parts.Length >= 3)
                {
                    if (int.TryParse(parts[0], out int seatId) &&
                        int.TryParse(parts[1], out int carNum) &&
                        int.TryParse(parts[2], out int seatNum))
                    {
                        result.Seats.Add(new ImportedSeatDto
                        {
                            SeatId = seatId,
                            CarNum = carNum,
                            SeatNum = seatNum
                        });
                    }
                }
                else if (currentSection.Contains("= REZERWACJE =") && parts.Length >= 5)
                {
                    if (int.TryParse(parts[0], out int resId) &&
                        int.TryParse(parts[1], out int seatId) &&
                        int.TryParse(parts[2], out int fromId) &&
                        int.TryParse(parts[3], out int toId))
                    {
                        result.Reservations.Add(new ImportedReservationDto
                        {
                            ReservationId = resId,
                            SeatId = seatId,
                            FromRouteStationId = fromId,
                            ToRouteStationId = toId,
                            State = parts[4].Trim('\"', ' ')
                        });
                    }
                }
            }

            result.Stations = result.Stations.OrderBy(s => s.Order).ToList();
            return result;
        }

        public List<LongestFreeSeatDto> GetLongestFreeSeatFromImport(ImportedRouteDataDto data, string? fromStationName = null, string? toStationName = null)
        {
            if (data.Stations == null || data.Stations.Count < 2)
            {
                throw new InvalidOperationException("Plik nie zawiera wystarczającej liczby stacji.");
            }

            if (data.Seats == null || !data.Seats.Any())
            {
                throw new InvalidOperationException("Plik nie zawiera listy miejsc w pociągu.");
            }

            var routeStations = data.Stations
                .OrderBy(s => s.Order)
                .ToList();

            int allSegments = routeStations.Count - 1;

            var stationIndexById = routeStations
                .Select((s, index) => new { s.RouteStationId, Index = index })
                .ToDictionary(x => x.RouteStationId, x => x.Index);

            int start = 0;
            int end = allSegments;

            if (!string.IsNullOrWhiteSpace(fromStationName))
            {
                var startStation = routeStations.FirstOrDefault(s =>
                    string.Equals(s.StationName.Trim(), fromStationName.Trim(), StringComparison.OrdinalIgnoreCase));

                if (startStation == null)
                    throw new InvalidOperationException("Stacja początkowa nie istnieje na wybranej trasie.");

                start = stationIndexById[startStation.RouteStationId];
            }

            if (!string.IsNullOrWhiteSpace(toStationName))
            {
                var endStation = routeStations.FirstOrDefault(s =>
                    string.Equals(s.StationName.Trim(), toStationName.Trim(), StringComparison.OrdinalIgnoreCase));

                if (endStation == null)
                    throw new InvalidOperationException($"Stacja końcowa '{toStationName}' nie istnieje na wybranej trasie.");

                end = stationIndexById[endStation.RouteStationId];
            }

            if (start >= end)
            {
                throw new InvalidOperationException("Stacja końcowa musi znajdować się za stacją początkową.");
            }

            var activeReservations = data.Reservations
                .Where(r => r.State != "Anulowana")
                .GroupBy(r => r.SeatId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var possibleLongestFreeList = new List<LongestFreeSeatDto>();

            foreach (var seat in data.Seats.OrderBy(s => s.CarNum).ThenBy(s => s.SeatNum))
            {
                bool[] isSegmentOccupied = new bool[allSegments];

                if (activeReservations.TryGetValue(seat.SeatId, out var seatReservations))
                {
                    foreach (var re in seatReservations)
                    {
                        if (stationIndexById.TryGetValue(re.FromRouteStationId, out int fromIdx) &&
                            stationIndexById.TryGetValue(re.ToRouteStationId, out int toIdx))
                        {
                            for (int seg = fromIdx; seg < toIdx && seg < allSegments; seg++)
                            {
                                isSegmentOccupied[seg] = true;
                            }
                        }
                    }
                }

                int currentLength = 0;
                int startSegmentIdx = -1;

                for (int seg = start; seg < end; seg++)
                {
                    if (!isSegmentOccupied[seg])
                    {
                        if (currentLength == 0) startSegmentIdx = seg;
                        currentLength++;
                    }
                    else
                    {
                        if (currentLength > 0 && startSegmentIdx >= 0)
                        {
                            possibleLongestFreeList.Add(new LongestFreeSeatDto
                            {
                                CarNum = seat.CarNum,
                                SeatNum = seat.SeatNum,
                                FromStationName = routeStations[startSegmentIdx].StationName,
                                ToStationName = routeStations[startSegmentIdx + currentLength].StationName,
                                FreeStationCount = currentLength
                            });
                            currentLength = 0;
                            startSegmentIdx = -1;
                        }
                    }
                }

                if (currentLength > 0 && startSegmentIdx >= 0)
                {
                    possibleLongestFreeList.Add(new LongestFreeSeatDto
                    {
                        CarNum = seat.CarNum,
                        SeatNum = seat.SeatNum,
                        FromStationName = routeStations[startSegmentIdx].StationName,
                        ToStationName = routeStations[startSegmentIdx + currentLength].StationName,
                        FreeStationCount = currentLength
                    });
                }
            }

            if (!possibleLongestFreeList.Any()) return new List<LongestFreeSeatDto>();

            int maxFreeSegments = possibleLongestFreeList.Max(x => x.FreeStationCount);
            return possibleLongestFreeList.Where(x => x.FreeStationCount == maxFreeSegments).ToList();
        }
    }
}