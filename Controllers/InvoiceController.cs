using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Helpers;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IPropertyService _propertyService;

        public InvoiceController(IInvoiceService invoiceService, IPropertyService propertyService)
        {
            _invoiceService = invoiceService;
            _propertyService = propertyService;
        }

        public async Task<IActionResult> Index(string? period)
        {
            return View(await _invoiceService.GetLedgerAsync(DisplayText.PeriodOrCurrent(period)));
        }

        public async Task<IActionResult> Preview(string? period)
        {
            var model = await _invoiceService.PreparePreviewAsync(DisplayText.PeriodOrCurrent(period));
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

            TempData["Success"] = $"Đã lập {createdCount} hóa đơn {DisplayText.PeriodName(model.Period)}";
            return RedirectToAction(nameof(Index), new { period = model.Period });
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _invoiceService.GetDetailsAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }

        public async Task<IActionResult> ExportPdf(int id)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);
            if (invoice == null) return NotFound();

            var property = await _propertyService.GetCurrentAsync();
            var pdfBytes = InvoicePdfGenerator.Generate(invoice, property);
            var fileName = $"HoaDon_{invoice.Contract?.Room?.RoomCode}_{invoice.Period}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        // 🆕 Sinh ảnh QR riêng để hiển thị trực tiếp trên trang Details
        public async Task<IActionResult> QrImage(int id, bool download = false)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);
            if (invoice == null) return NotFound();

            // Hóa đơn đã hủy thì không sinh mã QR (BR51)
            if (invoice.Status == NhaTroManagement.Models.Entities.InvoiceStatus.Cancelled) return NotFound();

            var remaining = invoice.TotalAmount - invoice.PaidAmount;
            var property = await _propertyService.GetCurrentAsync();

            if (remaining <= 0 || string.IsNullOrEmpty(property.BankBin) || string.IsNullOrEmpty(property.BankAccountNumber))
                return NotFound();

            var payload = VietQrHelper.BuildPayload(
                property.BankBin, property.BankAccountNumber,
                property.BankAccountHolder ?? "", remaining, invoice.InvoiceCode);
            var png = VietQrHelper.GeneratePng(payload);

            return download
                ? File(png, "image/png", $"QR_{invoice.InvoiceCode}.png")
                : File(png, "image/png");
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