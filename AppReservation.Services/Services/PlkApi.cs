using AppReservation.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace AppReservation.Services.Services
{
    public class PlkApi : IPlkApi
    {
        private readonly HttpClient _httpClient;

        public PlkApi(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public async Task<string?> GetRawScheduleAsync(string trainNum, DateTime date)
        {
            string formatedDate = date.ToString("yyyy-MM-dd"); //do QueryString
            string endpoint = $"schedules?dateFrom={formatedDate}&dateTo={formatedDate}";

            //Wtsłanie żądania GET do API
            var request = await _httpClient.GetAsync(endpoint);

            if (!request.IsSuccessStatusCode)
            {
                var errorBody = await request.Content.ReadAsStringAsync();
                Console.WriteLine($"[PLK API] Błąd {(int)request.StatusCode} ({request.ReasonPhrase})");
                Console.WriteLine($"[PLK API] Treść odpowiedzi: {errorBody}");
                return null;
            }

            //Zwrócenie surogo ciągu JSON (później dalsze parsowanie)
            return await request.Content.ReadAsStringAsync();
        }

        //Mock API
        /*
        public async Task<string?> GetRawScheduleAsync(string trainNum, DateTime date)
        {
            // Test bez API dopóki klucz nie zostanie aktywowany
            string mockJson = """
    {
        "stops": [
            { "stationName": "Warszawa Centralna", "departureTime": "2026-10-07T08:00:00" },
            { "stationName": "Opoczno Południe", "arrivalTime": "2026-10-07T08:50:00", "departureTime": "2026-10-07T08:52:00" },
            { "stationName": "Włoszczowa Północ", "arrivalTime": "2026-10-07T09:20:00", "departureTime": "2026-10-07T09:22:00" },
            { "stationName": "Kraków Główny", "arrivalTime": "2026-10-07T10:15:00" }
        ]
    }
    """;
            return await Task.FromResult(mockJson);
        }
        */

        // Pobranie słownika stacji z API i mapowanie do Dictionary (stationId -> stationName)
        public async Task<Dictionary<long, string>> GetStationDictionaryAsync()
        {
            var stationDict = new Dictionary<long, string>();

            // Pobieramy stacje ze słownika (pageSize=5000 pwinno zapobiec ucięciu danych)
            var request = await _httpClient.GetAsync("dictionaries/stations?pageSize=5000");
            if (!request.IsSuccessStatusCode)
            {
                return stationDict;
            }

            var json = await request.Content.ReadAsStringAsync();
            //sparsowanie json
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;


            JsonElement dataArray = default;
            // Czy root to tab. obiektów
            if (root.ValueKind == JsonValueKind.Array)
            {
                dataArray = root;
            }
            // Obiekt jest wrapperem (zawiera tab. w "items"/"stations"/"data")
            else if (root.ValueKind == JsonValueKind.Object)
            {
                if (!root.TryGetProperty("items", out dataArray) &&
                    !root.TryGetProperty("stations", out dataArray) &&
                    !root.TryGetProperty("data", out dataArray))
                {
                    return stationDict; //zwrócenie pustego słownika
                }
            }

            //dataArrayjest tab.
            if (dataArray.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in dataArray.EnumerateArray())
                {
                    long id = 0;
                    string name = string.Empty;

                    // Id stacji
                    if (item.TryGetProperty("stationId", out var idProp) || item.TryGetProperty("id", out idProp))
                    {
                        id = idProp.GetInt64();
                    }

                    // Nazwa stacji
                    if (item.TryGetProperty("name", out var nameProp) || item.TryGetProperty("stationName", out nameProp))
                    {
                        name = nameProp.GetString() ?? string.Empty;
                    }

                    if (id > 0 && !string.IsNullOrWhiteSpace(name))
                    {
                        stationDict[id] = name.Trim();
                    }
                }
            }

            return stationDict;
        }
    }
}
