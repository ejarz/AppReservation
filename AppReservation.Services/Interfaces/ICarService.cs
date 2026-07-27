using AppReservation.Services.DTO.Car;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppReservation.Services.Interfaces
{
    public interface ICarService
    {
        Task<IEnumerable<CarDto>> GetAllAsync();
        Task<IEnumerable<CarDto>> GetByTrainIdAsync(string trainId);
        Task<CarDetailsDto?> GetByIdAsync(int id);
        Task<CarDto> CreateAsync(CarCreateDto dto);
        Task<bool> UpdateAsync(int id, CarUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
