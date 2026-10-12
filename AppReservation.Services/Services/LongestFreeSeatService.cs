using AppReservation.DAL;
using AppReservation.Services.DTO.LongestFreeSeat;
using AppReservation.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace AppReservation.Services.Services;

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
            throw new ArgumentOutOfRangeException(nameof(routeId), "Nieprawidłowe ID trasy.");

        //Pobranie trasy->pociągu->wagonów->miejsc
        var route = await _context.Routes
            .Include(r => r.Train!)
                .ThenInclude(t => t.Cars)
                    .ThenInclude(c => c.Seats)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.RouteId == routeId);

        if (route == null)
            throw new InvalidOperationException("Wybrana trasa nie istnieje.");

        if (route.Train?.Cars == null || !route.Train.Cars.Any())
            throw new InvalidOperationException("Pociąg przypisany do tej trasy nie posiada wagonów.");

        //Pobranie stacji trasy w kolejności
        var routeStations = await _context.StationRoutes
            .Where(rs => rs.RouteId == routeId)
            .OrderBy(rs => rs.Order)
            .Include(rs => rs.Station)
            .AsNoTracking()
            .ToListAsync();

        if (routeStations.Count < 2)
            throw new InvalidOperationException("Wybrana trasa nie posiada wystarczającej liczby stacji.");

        //Pobranie rezerwacji dla trasy
        var reservations = await _context.Reservations
            .Where(r => r.RouteId == routeId /* && r.State != "Anulowana" */)
            .AsNoTracking()
            .ToListAsync();

        // Mapowanie do modelu wewn (encje bd -> model dto [taki sam dla zimportowanych])
        var importedData = new ImportedRouteDataDto
        {
            Stations = routeStations.Select(rs => new ImportedStationDto
            {
                RouteStationId = rs.StationRouteId,
                Order = rs.Order,
                StationName = rs.Station?.Name ?? string.Empty
            }).ToList(),

            // spłaszczanie listy miejsc z wagonów pociągu do jednej listy
            Seats = route.Train.Cars
                .Where(c => c.Seats != null)
                .SelectMany(c => c.Seats.Select(s => new ImportedSeatDto
                {
                    SeatId = s.SeatId,
                    CarNum = c.CarNum,
                    SeatNum = s.SeatNum
                })).ToList(),

            Reservations = reservations.Select(res => new ImportedReservationDto
            {
                ReservationId = res.ReservationId,
                SeatId = res.SeatId,
                FromRouteStationId = res.StationRouteFromId,
                ToRouteStationId = res.StationRouteToId,
                State = res.State
            }).ToList()
        };

        return GetLongestFreeSeatFromImport(importedData, fromStationName, toStationName);
    }

    public List<LongestFreeSeatDto> GetLongestFreeSeatFromImport(ImportedRouteDataDto data, string? fromStationName = null, string? toStationName = null)
    {
        if (data.Stations == null || data.Stations.Count < 2)
            throw new InvalidOperationException("Plik nie zawiera wystarczającej liczby stacji.");

        if (data.Seats == null || !data.Seats.Any())
            throw new InvalidOperationException("Plik nie zawiera listy miejsc w pociągu.");

        // Ustawienie stacji trasy w odpowiedniej kolejności
        var routeStations = data.Stations.OrderBy(s => s.Order).ToList();
        // Liczba segmentów między stacjami (n-1)
        int allSegments = routeStations.Count - 1;

        // Idx (0, n-1) na podst. RouteStationId
        var stationIndexById = routeStations
            .Select((s, index) => new { s.RouteStationId, Index = index })
            .ToDictionary(x => x.RouteStationId, x => x.Index);

        //Domyślnie - cała trasa
        int start = 0;
        int end = allSegments;

        //Jeśli wybrano stację pocz., to start -> jej idx
        if (!string.IsNullOrWhiteSpace(fromStationName))
        {
            var startStation = routeStations.FirstOrDefault(s =>
                string.Equals(s.StationName.Trim(), fromStationName.Trim(), StringComparison.OrdinalIgnoreCase));

            if (startStation == null)
                throw new InvalidOperationException($"Stacja początkowa '{fromStationName}' nie istnieje na wybranej trasie.");

            start = stationIndexById[startStation.RouteStationId];
        }

        // Jeśli wybrano stację końc., to end -> jej idx
        if (!string.IsNullOrWhiteSpace(toStationName))
        {
            var endStation = routeStations.FirstOrDefault(s =>
                string.Equals(s.StationName.Trim(), toStationName.Trim(), StringComparison.OrdinalIgnoreCase));

            if (endStation == null)
                throw new InvalidOperationException($"Stacja końcowa '{toStationName}' nie istnieje na wybranej trasie.");

            end = stationIndexById[endStation.RouteStationId];
        }

        if (start >= end)
            throw new InvalidOperationException("Stacja końcowa musi znajdować się za stacją początkową.");

        // Grupowanie rezerwacji po SeatId (szybszy dostęp)
        var activeReservations = (data.Reservations ?? new List<ImportedReservationDto>())
            //.Where(r => !string.Equals(r.State, "Anulowana", StringComparison.OrdinalIgnoreCase))
            .GroupBy(r => r.SeatId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var possibleLongestFreeList = new List<LongestFreeSeatDto>();

        foreach (var seat in data.Seats.OrderBy(s => s.CarNum).ThenBy(s => s.SeatNum))
        {
            //Tab. true-zajęte false-wolne (segmenty między stacjami seg, seg+1)
            bool[] isSegmentOccupied = new bool[allSegments];

            if (activeReservations.TryGetValue(seat.SeatId, out var seatReservations))
            {
                foreach (var re in seatReservations)
                {
                    // Odczyt idx. Jeśli rezerwacja jest poza zakresem stacji -> pomijamy ją
                    if (stationIndexById.TryGetValue(re.FromRouteStationId, out int fromIdx) &&
                        stationIndexById.TryGetValue(re.ToRouteStationId, out int toIdx))
                    {
                        // Wszystkie segmenty, gdzie jest rezerwacja -> true (zajęte)
                        for (int seg = Math.Max(0, fromIdx); seg < toIdx && seg < allSegments; seg++)
                        {
                            isSegmentOccupied[seg] = true;
                        }
                    }
                }
            }

            // Szukanie najdł. wolnego segmentu w zakresie start-end (gdzie isSegmentOccupied == false)
            int currentLength = 0;
            int startSegmentIdx = -1;

            for (int seg = start; seg < end; seg++)
            {
                if (!isSegmentOccupied[seg])
                {
                    //Początek nowego wolnego segmentu
                    if (currentLength == 0) startSegmentIdx = seg;
                    currentLength++;
                }
                else
                {
                    // Rezerwacja -> zamykanie bieżącego wolnego segmentu
                    if (currentLength > 0 && startSegmentIdx >= 0)
                    {
                        possibleLongestFreeList.Add(CreateDto(seat.CarNum, seat.SeatNum, routeStations, startSegmentIdx, currentLength));
                        currentLength = 0;
                        startSegmentIdx = -1;
                    }
                }
            }

            // Jeśli po zakończeniu pętli nadal jest wolny segment -> zostaje dodany
            if (currentLength > 0 && startSegmentIdx >= 0)
            {
                possibleLongestFreeList.Add(CreateDto(seat.CarNum, seat.SeatNum, routeStations, startSegmentIdx, currentLength));
            }
        }

        // Zwracanie tylko miejsc, które mają najdł. wolny segment
        if (!possibleLongestFreeList.Any())
            return new List<LongestFreeSeatDto>();

        // Znalezienie maksymalnej długości wolnego segmentu
        int maxFreeSegments = possibleLongestFreeList.Max(x => x.FreeStationCount);
        
        // Zwracanie tylko miejsc, które mają globalnie najdł. wolny segment
        return possibleLongestFreeList.Where(x => x.FreeStationCount == maxFreeSegments).ToList();
    }

    // Pomocnicze: Tworzy obiekt dto na podst. wyznaczonego przedziału wolnych segmentów
    private static LongestFreeSeatDto CreateDto(int carNum, int seatNum, List<ImportedStationDto> stations, int startIdx, int length)
    {
        return new LongestFreeSeatDto
        {
            CarNum = carNum,
            SeatNum = seatNum,
            FromStationName = stations[startIdx].StationName,
            ToStationName = stations[startIdx + length].StationName,
            FreeStationCount = length
        };
    }

    //Generowanie pliku Csv (stacje, miejsca, rezerwacje)
    public async Task<byte[]> ExportDataToCsvAsync(int routeId)
    {
        var route = await _context.Routes
            .Include(r => r.Train!)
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

        sb.AppendLine("[STATIONS]");
        sb.AppendLine("RouteStationId;Order;StationName");
        foreach (var st in routeStations)
        {
            sb.AppendLine($"{st.StationRouteId};{st.Order};{st.Station?.Name}");
        }

        sb.AppendLine();

        sb.AppendLine("[SEATS]");
        sb.AppendLine("SeatId;CarNum;SeatNum");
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

        sb.AppendLine();

        sb.AppendLine("[RESERVATIONS]");
        sb.AppendLine("ReservationId;SeatId;FromRouteStationId;ToRouteStationId;State");
        foreach (var res in reservations)
        {
            sb.AppendLine($"{res.ReservationId};{res.SeatId};{res.StationRouteFromId};{res.StationRouteToId};{res.State}");
        }

        // Żeby dobrze wyświetlały się polskie znaki
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    //Parsowanie CSV (ze stacjami, miejscami, rezerwacjami) na ob. ImportedROuteDataDto
    public ImportedRouteDataDto ParseCsvData(Stream stream)
    {
        var result = new ImportedRouteDataDto();

        // Odczyt
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
        string? line;
        string currentSection = string.Empty;

        while ((line = reader.ReadLine()) != null)
        {
            line = line.Trim();

            // Pomiń puste wiersze i komentarze #
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                continue;

            // Wykrywanie nagłówka
            if (line.StartsWith("[") && line.EndsWith("]"))
            {
                currentSection = line.ToUpperInvariant();
                continue;
            }

            // Ignorowanie wiersza nagłówkowego
            if (line.StartsWith("RouteStationId", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("SeatId", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("ReservationId", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var parts = line.Split(';');

            switch (currentSection)
            {
                case "[STATIONS]":
                    if (parts.Length >= 3 &&
                        int.TryParse(parts[0], out int stationId) &&
                        int.TryParse(parts[1], out int order))
                    {
                        result.Stations.Add(new ImportedStationDto
                        {
                            RouteStationId = stationId,
                            Order = order,
                            StationName = parts[2].Trim()
                        });
                    }
                    break;

                case "[SEATS]":
                    if (parts.Length >= 3 &&
                        int.TryParse(parts[0], out int seatId) &&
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
                    break;

                case "[RESERVATIONS]":
                    if (parts.Length >= 5 &&
                        int.TryParse(parts[0], out int resId) &&
                        int.TryParse(parts[1], out int resSeatId) &&
                        int.TryParse(parts[2], out int fromStId) &&
                        int.TryParse(parts[3], out int toStId))
                    {
                        result.Reservations.Add(new ImportedReservationDto
                        {
                            ReservationId = resId,
                            SeatId = resSeatId,
                            FromRouteStationId = fromStId,
                            ToRouteStationId = toStId,
                            State = parts[4].Trim()
                        });
                    }
                    break;
            }
        }

        // Sortowanie stacji po kolejności
        result.Stations = result.Stations.OrderBy(s => s.Order).ToList();

        return result;
    }
}