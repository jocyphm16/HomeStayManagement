using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;

namespace NhaTroManagement.Services.Interfaces
{
    // Đồ đạc, thiết bị trong phòng (2.3.1)
    public interface IAssetService
    {
        Task<RoomAsset?> GetByIdAsync(int id);
        Task<(RoomAsset? Asset, string? Error)> SaveAsync(AssetInput input);
        Task<(bool Success, string? Error, int? RoomId)> RemoveAsync(int id, string? reason);
    }

    // Biên bản nhận phòng, trả phòng (4.4.1) kèm kiểm kê (2.3.2)
    public interface IHandoverService
    {
        Task<HandoverFormViewModel?> PrepareAsync(int contractId, HandoverType type);
        Task<(bool Success, string? Error)> SaveAsync(HandoverFormViewModel input);
        Task<Handover?> GetAsync(int contractId, HandoverType type);
        Task<bool> IsWaterMeteredOnAsync(DateTime date);
    }

    // Sửa chữa (8.1) và tra cứu lịch sử bảo trì (8.2)
    public interface IRepairService
    {
        Task<List<Repair>> GetAllAsync();
        Task<RepairDetailsViewModel?> GetDetailsAsync(int id);
        Task<(int? RepairId, string? Error)> CreateAsync(RepairInput input);
        Task<(bool Success, string? Error)> AssignAsync(int id, RepairAssignInput input);
        Task<(bool Success, string? Error)> SaveResultAsync(int id, RepairResultInput input);
        Task<(bool Success, string? Error)> CancelAsync(int id, string? reason);
        Task FillFormAsync(RepairInput input);
    }
}
