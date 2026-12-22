using NhaTroManagement.Helpers;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IPaymentRepository paymentRepository, IInvoiceRepository invoiceRepository, IUnitOfWork unitOfWork)
        {
            _paymentRepository = paymentRepository;
            _invoiceRepository = invoiceRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool Success, string? Error)> RecordPaymentAsync(PaymentInput input)
        {
            if (input.Amount <= 0)
                return (false, "Số tiền thanh toán phải lớn hơn 0");

            var invoice = await _invoiceRepository.GetByIdAsync(input.InvoiceId);
            if (invoice == null)
                return (false, "Không tìm thấy hóa đơn");

            // BR51: không thu tiền trên hóa đơn đã hủy
            if (invoice.Status == InvoiceStatus.Cancelled)
                return (false, "Hóa đơn này đã hủy, không thể thu tiền");

            var remaining = invoice.TotalAmount - invoice.PaidAmount;
            if (input.Amount > remaining)
                return (false, $"Số tiền vượt quá số còn thiếu ({remaining:N0}đ)");

            var date = input.Date?.Date ?? DateTime.Today;
            if (date > DateTime.Today) return (false, "Ngày nhận tiền không được ở tương lai");

            // Chuyển khoản: chủ nhà trọ đã tự xem tiền về trong ứng dụng ngân hàng rồi mới ghi (BR49, BR50)
            string? code = null;
            if (input.Method == PaymentMethod.ChuyenKhoan)
            {
                code = TransactionCode.Normalize(input.TransactionCode);
                if (code == null) return (false, "Chuyển khoản phải có mã giao dịch, xem trong ứng dụng ngân hàng");
                if (await _paymentRepository.TransactionCodeExistsAsync(code))
                    return (false, $"Mã giao dịch {code} đã được ghi trước đó");
            }
            else if (input.Method != PaymentMethod.TienMat)
            {
                return (false, "Chọn tiền mặt hoặc chuyển khoản");
            }

            var payment = new Payment
            {
                InvoiceId = input.InvoiceId,
                Amount = input.Amount,
                Method = input.Method,
                TransactionCode = code,
                PaymentDate = date == DateTime.Today ? DateTime.Now : date,
                Note = string.IsNullOrWhiteSpace(input.Note) ? null : input.Note.Trim()
            };

            invoice.PaidAmount += input.Amount;
            SetStatus(invoice);

            // Khoản thu và số đã thu của hóa đơn ghi cùng lúc (L14)
            await _unitOfWork.InTransactionAsync(async () =>
            {
                await _paymentRepository.AddAsync(payment);
                await _invoiceRepository.UpdateAsync(invoice);
            });
            return (true, null);
        }

        // Ghi nhầm số tiền hoặc nhầm phòng: hủy kèm lý do, không xóa (6.2.4, BR52)
        public async Task<(bool Success, string? Error, int? InvoiceId)> CancelAsync(int paymentId, string? reason)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null) return (false, "Không tìm thấy khoản thu", null);
            if (payment.CancelledAt != null) return (false, "Khoản thu này đã hủy trước đó", payment.InvoiceId);
            if (string.IsNullOrWhiteSpace(reason)) return (false, "Nhập lý do hủy", payment.InvoiceId);

            var invoice = await _invoiceRepository.GetByIdAsync(payment.InvoiceId);
            if (invoice == null) return (false, "Không tìm thấy hóa đơn", null);

            payment.CancelledAt = DateTime.Now;
            payment.CancelReason = reason.Trim();
            invoice.PaidAmount -= payment.Amount;
            SetStatus(invoice);

            await _unitOfWork.InTransactionAsync(async () =>
            {
                await _paymentRepository.SaveAsync();
                await _invoiceRepository.UpdateAsync(invoice);
            });
            return (true, null, invoice.Id);
        }

        public async Task<PaymentHistoryViewModel> GetHistoryAsync(string period)
        {
            DisplayText.TryParsePeriod(period, out var month);
            return new PaymentHistoryViewModel
            {
                Period = period,
                Payments = await _paymentRepository.GetBetweenAsync(month, month.AddMonths(1))
            };
        }

        private static void SetStatus(Invoice invoice)
        {
            invoice.Status = invoice.PaidAmount <= 0 ? InvoiceStatus.ChuaThu
                : invoice.PaidAmount >= invoice.TotalAmount ? InvoiceStatus.DaThuDu
                : InvoiceStatus.ThuMotPhan;
        }
    }
}
