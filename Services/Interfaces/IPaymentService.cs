namespace NhaTroManagement.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<(bool Success, string? Error)> RecordPaymentAsync(int invoiceId, decimal amount, string? note);
    }
}