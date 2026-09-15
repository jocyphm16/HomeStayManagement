using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task AddAsync(Payment payment);
        Task<List<Payment>> GetByInvoiceIdAsync(int invoiceId);
    }
}