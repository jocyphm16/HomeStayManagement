using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IInvoiceRepository _invoiceRepository;

        public PaymentService(IPaymentRepository paymentRepository, IInvoiceRepository invoiceRepository)
        {
            _paymentRepository = paymentRepository;
            _invoiceRepository = invoiceRepository;
        }

        public async Task<(bool Success, string? Error)> RecordPaymentAsync(int invoiceId, decimal amount, string? note)
        {
            if (amount <= 0)
                return (false, "Số tiền thanh toán phải lớn hơn 0");

            var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);
            if (invoice == null)
                return (false, "Không tìm thấy hóa đơn");

            var remaining = invoice.TotalAmount - invoice.PaidAmount;
            if (amount > remaining)
                return (false, $"Số tiền vượt quá số còn thiếu ({remaining:N0}đ)");

            var payment = new Payment
            {
                InvoiceId = invoiceId,
                Amount = amount,
                Note = note
            };
            await _paymentRepository.AddAsync(payment);

            // Cập nhật lại Invoice: cộng dồn PaidAmount, tự suy ra Status
            invoice.PaidAmount += amount;
            invoice.Status = invoice.PaidAmount >= invoice.TotalAmount
                ? InvoiceStatus.DaThuDu
                : InvoiceStatus.ThuMotPhan;

            await _invoiceRepository.UpdateAsync(invoice);

            return (true, null);
        }
    }
}