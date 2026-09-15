using NhaTroManagement.Models.ViewModels;

namespace NhaTroManagement.Services.Interfaces
{
    public interface IMeterReadingService
    {
        Task<MeterReadingBatchViewModel> PrepareBatchFormAsync(string period);
        Task<(bool Success, List<string> Errors)> SaveBatchAsync(MeterReadingBatchViewModel model);
    }
}