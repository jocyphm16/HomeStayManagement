using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;

namespace NhaTroManagement.Services.Interfaces
{
    public interface IInvoiceService
    {
        Task<InvoiceBatchPreviewViewModel> PreparePreviewAsync(string period);

        Task<(bool Success, List<string> Errors, int CreatedCount)> ConfirmBatchAsync(
            string period, List<InvoiceAdjustmentInput> adjustments);

        Task<List<Invoice>> GetAllAsync();
        Task<Invoice?> GetByIdAsync(int id);
        Task<InvoiceLedgerViewModel> GetLedgerAsync(string period);
        Task<InvoiceDetailsViewModel?> GetDetailsAsync(int id);
        Task<List<DebtorViewModel>> GetDebtorsAsync();
        Task<(bool Success, string? Error)> CancelAsync(int invoiceId);
    }
}