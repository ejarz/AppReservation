using AppReservation.Services.DTO.Train;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Interfaces
{
    public interface ITrainServicecs
    {
        Task<IEnumerable<TrainDto>> GetAllAsync();
        Task<TrainDetailsDto?> GetByIdAsync(string id);
        Task<TrainDto> CreateAsync(TrainCreateDto dto);
        Task<bool> UpdateAsync(string id, TrainCreateDto dto);
        Task<bool> DeleteAsync(string id);
    }
}
