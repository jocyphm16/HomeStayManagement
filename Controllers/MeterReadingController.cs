using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    public class MeterReadingController : Controller
    {
        private readonly IMeterReadingService _meterReadingService;

        public MeterReadingController(IMeterReadingService meterReadingService)
        {
            _meterReadingService = meterReadingService;
        }

        public async Task<IActionResult> Index(string? period)
        {
            period ??= DateTime.Today.ToString("yyyy-MM");
            var model = await _meterReadingService.PrepareBatchFormAsync(period);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(MeterReadingBatchViewModel model)
        {
            var (success, errors) = await _meterReadingService.SaveBatchAsync(model);

            if (!success)
            {
                TempData["Errors"] = errors;
                // Load lại form với dữ liệu mới nhất (bao gồm những dòng vừa lưu thành công)
                var refreshed = await _meterReadingService.PrepareBatchFormAsync(model.Period);
                return View(refreshed);
            }

            TempData["Success"] = "Đã lưu chỉ số điện/nước thành công";
            return RedirectToAction(nameof(Index), new { period = model.Period });
        }
    }
}