using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Helpers;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    // Đồ đạc, thiết bị trong phòng (2.3.1). Danh sách nằm ở trang chi tiết phòng.
    public class AssetController : Controller
    {
        private readonly IAssetService _assetService;
        private readonly IRoomService _roomService;

        public AssetController(IAssetService assetService, IRoomService roomService)
        {
            _assetService = assetService;
            _roomService = roomService;
        }

        public async Task<IActionResult> Create(int roomId, int? contractId, HandoverType? handover)
        {
            var room = await _roomService.GetByIdAsync(roomId);
            if (room == null) return NotFound();
            ViewBag.ReturnContractId = contractId;
            ViewBag.ReturnHandover = handover;
            return View("Edit", new AssetInput { RoomId = roomId, Room = room });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var asset = await _assetService.GetByIdAsync(id);
            if (asset == null) return NotFound();

            return View(new AssetInput
            {
                Id = asset.Id,
                RoomId = asset.RoomId,
                Name = asset.Name,
                Quantity = asset.Quantity,
                Condition = asset.Condition,
                CompensationValue = asset.CompensationValue,
                Note = asset.Note,
                AddedDate = asset.AddedDate,
                Room = asset.Room
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AssetInput input, int? contractId, HandoverType? handover)
        {
            if (ModelState.IsValid)
            {
                var (asset, error) = await _assetService.SaveAsync(input);
                if (asset != null)
                {
                    TempData["Success"] = $"Đã lưu {asset.Name}.";
                    // Đang lập biên bản thì quay lại biên bản
                    if (contractId.HasValue && handover.HasValue)
                        return RedirectToAction("Handover", "Contract", new { id = contractId, type = handover });
                    return RedirectToAction("Details", "Room", new { id = asset.RoomId }, "do-dac");
                }
                ModelState.AddModelError(string.Empty, error!);
            }

            input.Room = await _roomService.GetByIdAsync(input.RoomId);
            ViewBag.ReturnContractId = contractId;
            ViewBag.ReturnHandover = handover;
            return input.Room == null ? NotFound() : View(input);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id, string? reason)
        {
            var (success, error, roomId) = await _assetService.RemoveAsync(id, reason);
            if (roomId == null) return NotFound();

            if (success) TempData["Success"] = "Đã bỏ món đồ khỏi phòng. Biên bản và lịch sử sửa chữa cũ vẫn giữ.";
            else TempData["Error"] = error;
            return RedirectToAction("Details", "Room", new { id = roomId }, "do-dac");
        }
    }
}
