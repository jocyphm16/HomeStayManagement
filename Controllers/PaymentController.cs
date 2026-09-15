using Microsoft.AspNetCore.Mvc;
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int invoiceId, decimal amount, string? note)
        {
            var (success, error) = await _paymentService.RecordPaymentAsync(invoiceId, amount, note);

            if (!success)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Ghi nhận thanh toán thành công";

            return RedirectToAction("Details", "Invoice", new { id = invoiceId });
        }
    }
}