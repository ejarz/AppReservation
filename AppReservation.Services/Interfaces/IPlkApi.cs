using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Interfaces
{
    public interface IPlkApi
    {
        Task<string?> GetRawScheduleAsync(string trainNumber, DateTime date);
        Task<Dictionary<long, string>> GetStationDictionaryAsync();
    }
}
