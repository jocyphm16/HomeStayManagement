using NhaTroManagement.Helpers;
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
            var model = await _meterReadingService.PrepareBatchFormAsync(DisplayText.PeriodOrCurrent(period));
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(MeterReadingBatchViewModel model)
        {
            model.Period = DisplayText.PeriodOrCurrent(model.Period);
            var (success, errors) = await _meterReadingService.SaveBatchAsync(model);

            if (!success)
            {
                TempData["Errors"] = errors;
                // Load lại form với dữ liệu mới nhất (bao gồm những dòng vừa lưu thành công)
                var refreshed = await _meterReadingService.PrepareBatchFormAsync(model.Period);
                return View(refreshed);
            }

            TempData["Success"] = $"Đã lưu chỉ số {DisplayText.PeriodName(model.Period)}";
            return RedirectToAction(nameof(Index), new { period = model.Period });
        }

        // Sửa chỉ số ghi sai (5.2.2)
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _meterReadingService.PrepareAdjustAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MeterAdjustInput input)
        {
            if (ModelState.IsValid)
            {
                var (success, error) = await _meterReadingService.AdjustAsync(input);
                if (success)
                {
                    var saved = await _meterReadingService.PrepareAdjustAsync(input.Id);
                    TempData["Success"] = $"Đã sửa chỉ số {DisplayText.PeriodName(saved!.Reading!.Period)} phòng {saved.Reading.Contract?.Room?.RoomCode}. Số trước khi sửa đã được lưu lại.";
                    return RedirectToAction(nameof(Index), new { period = saved.Reading.Period });
                }
                ModelState.AddModelError(string.Empty, error!);
            }
            var model = await _meterReadingService.PrepareAdjustAsync(input.Id);
            if (model == null) return NotFound();
            model.ElectricityOld = input.ElectricityOld;
            model.ElectricityNew = input.ElectricityNew;
            model.WaterOld = input.WaterOld;
            model.WaterNew = input.WaterNew;
            model.Reason = input.Reason;
            return View(model);
        }
    }
}