using NhaTroManagement.Models.ViewModels;

namespace NhaTroManagement.Services.Interfaces
{
    // Tiền cọc và tạm ứng đang giữ hộ khách
    public interface IHeldMoneyService
    {
        Task<(bool Success, string? Error)> CollectAsync(HeldMoneyInput input);
        Task<(bool Success, string? Error, int? ContractId)> CancelAsync(int entryId, string? reason);
    }
}
