using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IRoomRepository
    {
        Task<List<Room>> GetAllAsync();
        Task<Room?> GetByIdAsync(int id);
        Task<bool> ExistsByCodeAsync(int propertyId, string roomCode, int? excludeId = null);
        Task AddAsync(Room room);
        Task UpdateAsync(Room room);
        Task DeleteAsync(Room room);
        Task<bool> HasContractsAsync(int roomId);
        Task UpdateStatusAsync(int roomId, RoomStatus status);
    }
}