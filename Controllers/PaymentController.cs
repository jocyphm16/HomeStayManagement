using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Helpers;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // Các lần thu tiền hóa đơn trong tháng (6.2.5)
        public async Task<IActionResult> Index(string? period)
        {
            return View(await _paymentService.GetHistoryAsync(DisplayText.PeriodOrCurrent(period)));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaymentInput input)
        {
            var (success, error) = await _paymentService.RecordPaymentAsync(input);

            if (!success)
                TempData["Error"] = error;
            else
                TempData["Success"] = input.Method == PaymentMethod.ChuyenKhoan
                    ? $"Đã ghi nhận chuyển khoản {input.Amount:N0}đ."
                    : $"Đã ghi nhận thu tiền mặt {input.Amount:N0}đ.";

            return RedirectToAction("Details", "Invoice", new { id = input.InvoiceId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, string? reason)
        {
            var (success, error, invoiceId) = await _paymentService.CancelAsync(id, reason);
            if (invoiceId == null) return NotFound();

            if (success) TempData["Success"] = "Đã hủy khoản thu ghi nhầm. Số còn phải thu đã tính lại.";
            else TempData["Error"] = error;
            return RedirectToAction("Details", "Invoice", new { id = invoiceId });
        }
    }
}
