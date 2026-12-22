using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task AddAsync(Payment payment);
        Task<Payment?> GetByIdAsync(int id);
        Task<List<Payment>> GetByInvoiceIdAsync(int invoiceId);
        Task<List<Payment>> GetBetweenAsync(DateTime from, DateTime to);
        Task SaveAsync();

        // Mã giao dịch đã dùng cho khoản thu hóa đơn hoặc tiền cọc, tạm ứng chưa hủy (BR50)
        Task<bool> TransactionCodeExistsAsync(string code);
    }
}
