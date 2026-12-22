using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Helpers;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    // Sửa chữa (8.1) và lịch sử bảo trì (8.2)
    public class RepairController : Controller
    {
        private readonly IRepairService _repairService;

        public RepairController(IRepairService repairService)
        {
            _repairService = repairService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _repairService.GetAllAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _repairService.GetDetailsAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }

        public async Task<IActionResult> Create(int? roomId, int? assetId, RepairKind? kind)
        {
            var model = new RepairInput { RoomId = roomId ?? 0, AssetId = assetId, Kind = kind ?? RepairKind.SuaChua };
            await _repairService.FillFormAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RepairInput input)
        {
            // Phần hẹn thợ và kết quả chỉ kiểm khi được dùng
            if (!input.AlreadyDone)
                foreach (var key in ModelState.Keys.Where(k => k.StartsWith("Result.")).ToList()) ModelState.Remove(key);
            if (input.Kind != RepairKind.LapThem)
                foreach (var key in ModelState.Keys.Where(k => k.StartsWith("NewAsset")).ToList()) ModelState.Remove(key);

            if (ModelState.IsValid)
            {
                var (repairId, error) = await _repairService.CreateAsync(input);
                if (repairId.HasValue)
                {
                    TempData["Success"] = input.AlreadyDone ? "Đã ghi lại lần sửa chữa." : "Đã ghi việc cần sửa.";
                    return RedirectToAction(nameof(Details), new { id = repairId });
                }
                ModelState.AddModelError(string.Empty, error!);
            }

            await _repairService.FillFormAsync(input);
            return View(input);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(int id, [Bind(Prefix = "Assign")] RepairAssignInput input)
        {
            var (success, error) = ModelState.IsValid
                ? await _repairService.AssignAsync(id, input)
                : (false, FirstError());
            if (success) TempData["Success"] = "Đã lưu lịch hẹn thợ.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Result(int id, [Bind(Prefix = "Result")] RepairResultInput input)
        {
            var (success, error) = ModelState.IsValid
                ? await _repairService.SaveResultAsync(id, input)
                : (false, FirstError());
            if (success) TempData["Success"] = input.Payer == RepairPayer.Khach && input.ActualCost > 0
                ? "Đã ghi kết quả. Tiền sửa sẽ được cộng vào hóa đơn kế tiếp của phòng."
                : "Đã ghi kết quả.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, string? reason)
        {
            var (success, error) = await _repairService.CancelAsync(id, reason);
            if (success) TempData["Success"] = "Đã hủy việc sửa chữa.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), new { id });
        }

        private string FirstError() => ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
    }
}
