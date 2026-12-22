using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Services.Interfaces
{
    public interface IRoomService
    {
        Task<List<Room>> GetAllAsync();
        Task<List<RoomListItem>> GetListAsync();
        Task<RoomDetailsViewModel?> GetDetailsAsync(int id);
        Task<Room?> GetByIdAsync(int id);
        Task<(bool Success, string? Error)> CreateAsync(Room room);
        // status chỉ được dùng khi phòng không có khách: trống hoặc đang sửa chữa (BR07)
        Task<(bool Success, string? Error)> UpdateAsync(int id, string roomCode, decimal area, decimal baseRent, RoomStatus? status);
        Task<(bool Success, string? Error)> RetireAsync(int id);
        Task<(bool Success, string? Error)> RestoreAsync(int id);
        Task<(bool Success, string? Error)> DeleteAsync(int id);
    }
}