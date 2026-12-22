using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IAssetRepository
    {
        Task<List<RoomAsset>> GetByRoomAsync(int roomId);
        Task<RoomAsset?> GetByIdAsync(int id);
        Task AddAsync(RoomAsset asset);
        Task SaveAsync();
        Task DeleteAsync(RoomAsset asset);
        Task<bool> IsReferencedAsync(int assetId);
    }
}
