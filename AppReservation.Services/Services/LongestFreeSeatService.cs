using AppReservation.DAL;
using AppReservation.Services.DTO.LongestFreeSeat;
using AppReservation.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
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

            int totalSegments = routeStations.Count - 1;

            //od 0 do n-1
            var stationIndexById = routeStations
                .Select((s, index) => new { s.StationRouteId, Index = index })
                .ToDictionary(x => x.StationRouteId, x => x.Index);

            // zakres okna segmentów/odcinków
            int start = 0;
            int end = totalSegments;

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

            var candidateList = new List<LongestFreeSeatDto>();

            // sprawdzenie każdego miejsca
            foreach (var car in route.Train.Cars.OrderBy(c => c.CarNum))
            {
                if (car.Seats == null) continue;

                foreach (var seat in car.Seats.OrderBy(s => s.SeatNum))
                {
                    // Tab, czy poszczególne odcinki trasy są zajęte czy wolne
                    bool[] isSegmentOccupied = new bool[totalSegments];

                    if (reservationsBySeat.TryGetValue(seat.SeatId, out var seatReservations))
                    {
                        foreach (var res in seatReservations)
                        {
                            if (stationIndexById.TryGetValue(res.StationRouteFromId, out int fromIdx) &&
                                stationIndexById.TryGetValue(res.StationRouteToId, out int toIdx))
                            {
                                // jak rezerwacja -> blokuje odcinki od fromIdx do (toIdx - 1)
                                for (int seg = fromIdx; seg < toIdx && seg < totalSegments; seg++)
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
                                candidateList.Add(new LongestFreeSeatDto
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
                        candidateList.Add(new LongestFreeSeatDto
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

            if (!candidateList.Any()) return new List<LongestFreeSeatDto>();

            int maxFreeSegments = candidateList.Max(x => x.FreeStationCount);
            return candidateList.Where(x => x.FreeStationCount == maxFreeSegments).ToList();
        }
    }
}