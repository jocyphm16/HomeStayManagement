using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Helpers;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private readonly ISystemSettingsService _settingsService;

        public InvoiceController(IInvoiceService invoiceService, ISystemSettingsService settingsService)
        {
            _invoiceService = invoiceService;
            _settingsService = settingsService;
        }

        public async Task<IActionResult> Index()
        {
            var invoices = await _invoiceService.GetAllAsync();
            var visibleInvoices = invoices
                .Where(i => i.Status != NhaTroManagement.Models.Entities.InvoiceStatus.Cancelled)
                .ToList();
            return View(visibleInvoices);
        }

        public async Task<IActionResult> Preview(string? period)
        {
            period ??= DateTime.Today.ToString("yyyy-MM");
            var model = await _invoiceService.PreparePreviewAsync(period);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(InvoiceBatchPreviewViewModel model)
        {
            var adjustments = model.Rows
                .Where(r => r.ContractId > 0)
                .Select(r => new InvoiceAdjustmentInput
                {
                    ContractId = r.ContractId,
                    OtherFeeAmount = r.OtherFeeAmount ?? 0,
                    OtherFeeNote = r.OtherFeeNote,
                    DiscountAmount = r.DiscountAmount ?? 0,
                    DiscountNote = r.DiscountNote
                })
                .ToList();

            var (success, errors, createdCount) = await _invoiceService.ConfirmBatchAsync(model.Period, adjustments);

            if (!success)
            {
                TempData["Errors"] = errors;
                return RedirectToAction(nameof(Preview), new { period = model.Period });
            }

            TempData["Success"] = $"Đã tạo {createdCount} hóa đơn cho kỳ {model.Period}";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);
            if (invoice == null) return NotFound();
            return View(invoice);
        }

        public async Task<IActionResult> ExportPdf(int id)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);
            if (invoice == null) return NotFound();

            var settings = await _settingsService.GetCurrentAsync();
            var pdfBytes = InvoicePdfGenerator.Generate(invoice, settings);
            var fileName = $"HoaDon_{invoice.Contract?.Room?.RoomCode}_{invoice.Period}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        // 🆕 Sinh ảnh QR riêng để hiển thị trực tiếp trên trang Details
        public async Task<IActionResult> QrImage(int id)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);
            if (invoice == null) return NotFound();

            var remaining = invoice.TotalAmount - invoice.PaidAmount;
            var settings = await _settingsService.GetCurrentAsync();

            if (remaining <= 0 || string.IsNullOrEmpty(settings.BankBin) || string.IsNullOrEmpty(settings.BankAccountNumber))
                return NotFound();

            var payload = VietQrHelper.BuildPayload(
                settings.BankBin, settings.BankAccountNumber,
                settings.BankAccountHolder ?? "", remaining, invoice.InvoiceCode);
            var png = VietQrHelper.GeneratePng(payload);

            return File(png, "image/png");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var (success, error) = await _invoiceService.CancelAsync(id);

            if (!success)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Đã hủy hóa đơn. Bạn có thể tạo lại hóa đơn cho kỳ này nếu cần.";

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}