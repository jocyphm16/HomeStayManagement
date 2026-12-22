using NhaTroManagement.Models.ViewModels;

namespace NhaTroManagement.Services.Interfaces
{
    public interface IMeterReadingService
    {
        Task<MeterReadingBatchViewModel> PrepareBatchFormAsync(string period);
        Task<(bool Success, List<string> Errors)> SaveBatchAsync(MeterReadingBatchViewModel model);

        // Sửa chỉ số ghi sai (5.2.2)
        Task<MeterAdjustInput?> PrepareAdjustAsync(int id);
        Task<(bool Success, string? Error)> AdjustAsync(MeterAdjustInput input);
    }
}
