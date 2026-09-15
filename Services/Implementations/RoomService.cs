using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;

        public RoomService(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task<List<Room>> GetAllAsync() => await _roomRepository.GetAllAsync();

        public async Task<Room?> GetByIdAsync(int id) => await _roomRepository.GetByIdAsync(id);

        public async Task<(bool Success, string? Error)> CreateAsync(Room room)
        {
            if (await _roomRepository.ExistsByCodeAsync(room.RoomCode))
                return (false, $"Mã phòng '{room.RoomCode}' đã tồn tại");

            await _roomRepository.AddAsync(room);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> UpdateAsync(Room room)
        {
            if (await _roomRepository.ExistsByCodeAsync(room.RoomCode, room.Id))
                return (false, $"Mã phòng '{room.RoomCode}' đã tồn tại");

            await _roomRepository.UpdateAsync(room);
            return (true, null);
        }
    }
}