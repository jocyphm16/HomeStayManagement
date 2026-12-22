using NhaTroManagement.Models.ViewModels;

namespace NhaTroManagement.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<(bool Success, string? Error)> RecordPaymentAsync(PaymentInput input);
        Task<(bool Success, string? Error, int? InvoiceId)> CancelAsync(int paymentId, string? reason);
        Task<PaymentHistoryViewModel> GetHistoryAsync(string period);
    }
}
