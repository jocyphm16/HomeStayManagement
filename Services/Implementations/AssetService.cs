using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class AssetService : IAssetService
    {
        private readonly IAssetRepository _assetRepository;
        private readonly IRoomRepository _roomRepository;

        public AssetService(IAssetRepository assetRepository, IRoomRepository roomRepository)
        {
            _assetRepository = assetRepository;
            _roomRepository = roomRepository;
        }

        public async Task<RoomAsset?> GetByIdAsync(int id) => await _assetRepository.GetByIdAsync(id);

        public async Task<(RoomAsset? Asset, string? Error)> SaveAsync(AssetInput input)
        {
            RoomAsset? asset;
            if (input.Id == 0)
            {
                if (await _roomRepository.GetByIdAsync(input.RoomId) == null) return (null, "Phòng không tồn tại");
                asset = new RoomAsset { RoomId = input.RoomId };
            }
            else
            {
                asset = await _assetRepository.GetByIdAsync(input.Id);
                if (asset == null) return (null, "Không tìm thấy món đồ");
                if (!asset.IsInUse) return (null, "Món đồ này đã bỏ khỏi phòng");
            }

            asset.Name = input.Name.Trim();
            asset.Quantity = input.Quantity;
            asset.Condition = input.Condition;
            asset.CompensationValue = input.CompensationValue;
            asset.Note = string.IsNullOrWhiteSpace(input.Note) ? null : input.Note.Trim();
            asset.AddedDate = input.AddedDate.Date;

            if (asset.Id == 0) await _assetRepository.AddAsync(asset);
            else await _assetRepository.SaveAsync();
            return (asset, null);
        }

        // Đồ chưa từng có trong biên bản hay lần sửa nào thì xóa hẳn (ví dụ nhập nhầm); có rồi thì chỉ ghi ngày bỏ
        public async Task<(bool Success, string? Error, int? RoomId)> RemoveAsync(int id, string? reason)
        {
            var asset = await _assetRepository.GetByIdAsync(id);
            if (asset == null) return (false, "Không tìm thấy món đồ", null);
            if (!asset.IsInUse) return (false, "Món đồ này đã bỏ khỏi phòng", asset.RoomId);

            if (!await _assetRepository.IsReferencedAsync(id))
            {
                await _assetRepository.DeleteAsync(asset);
                return (true, null, asset.RoomId);
            }

            asset.RemovedDate = DateTime.Today;
            asset.RemovedReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
            await _assetRepository.SaveAsync();
            return (true, null, asset.RoomId);
        }
    }
}
