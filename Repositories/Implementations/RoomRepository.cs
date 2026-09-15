using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class RoomRepository : IRoomRepository
    {
        private readonly ApplicationDbContext _context;

        public RoomRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Room>> GetAllAsync()
        {
            return await _context.Rooms.OrderBy(r => r.RoomCode).ToListAsync();
        }

        public async Task<Room?> GetByIdAsync(int id)
        {
            return await _context.Rooms.FindAsync(id);
        }

        public async Task<bool> ExistsByCodeAsync(string roomCode, int? excludeId = null)
        {
            return await _context.Rooms
                .AnyAsync(r => r.RoomCode == roomCode && (excludeId == null || r.Id != excludeId));
        }

        public async Task AddAsync(Room room)
        {
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Room room)
        {
            room.UpdatedAt = DateTime.Now;
            _context.Rooms.Update(room);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(int roomId, RoomStatus status)
        {
            var room = await _context.Rooms.FindAsync(roomId);
            if (room != null)
            {
                room.Status = status;
                room.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }
    }
}