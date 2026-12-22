using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class AssetRepository : IAssetRepository
    {
        private readonly ApplicationDbContext _context;

        public AssetRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoomAsset>> GetByRoomAsync(int roomId) =>
            await _context.RoomAssets.Where(a => a.RoomId == roomId)
                .OrderBy(a => a.RemovedDate.HasValue).ThenBy(a => a.Name).ToListAsync();

        public async Task<RoomAsset?> GetByIdAsync(int id) =>
            await _context.RoomAssets.Include(a => a.Room).FirstOrDefaultAsync(a => a.Id == id);

        public async Task AddAsync(RoomAsset asset)
        {
            _context.RoomAssets.Add(asset);
            await _context.SaveChangesAsync();
        }

        public async Task SaveAsync() => await _context.SaveChangesAsync();

        public async Task DeleteAsync(RoomAsset asset)
        {
            _context.RoomAssets.Remove(asset);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsReferencedAsync(int assetId) =>
            await _context.HandoverItems.AnyAsync(i => i.AssetId == assetId)
            || await _context.Repairs.AnyAsync(r => r.AssetId == assetId);
    }
}
