using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IRoomRepository
    {
        Task<List<Room>> GetAllAsync();
        Task<Room?> GetByIdAsync(int id);
        Task<bool> ExistsByCodeAsync(string roomCode, int? excludeId = null);
        Task AddAsync(Room room);
        Task UpdateAsync(Room room);

        // Thêm phương thức UpdateStatusAsync vào đây
        Task UpdateStatusAsync(int roomId, RoomStatus status);
    }
}