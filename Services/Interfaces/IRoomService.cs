using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Services.Interfaces
{
    public interface IRoomService
    {
        Task<List<Room>> GetAllAsync();
        Task<Room?> GetByIdAsync(int id);
        Task<(bool Success, string? Error)> CreateAsync(Room room);
        Task<(bool Success, string? Error)> UpdateAsync(Room room);
    }
}