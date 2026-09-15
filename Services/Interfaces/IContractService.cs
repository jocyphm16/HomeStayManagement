using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Services.Interfaces
{
    public interface IContractService
    {
        Task<List<Contract>> GetAllAsync();
        Task<Contract?> GetByIdAsync(int id);

        Task<(bool Success, string? Error, decimal? UpfrontTotal)> CreateAsync(
            int roomId, int tenantId, DateTime startDate, DateTime? endDate, decimal rentPrice);

        Task<(bool Success, string? Error, decimal? RefundAmount)> TerminateAsync(int contractId);

        Task<(bool Success, string? Error)> RenewAsync(int contractId, DateTime newEndDate, decimal? newRentPrice);

        // 🆕 Xác nhận KHÔNG gia hạn — kích hoạt việc trừ tạm ứng vào tiền thuê từ đây trở đi
        Task<(bool Success, string? Error)> ConfirmNotRenewingAsync(int contractId);

        Task<decimal> GetOutstandingDebtAsync(int contractId);
    }
}