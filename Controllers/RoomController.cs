using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    public class RoomController : Controller
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _roomService.GetListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _roomService.GetDetailsAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }

        public IActionResult Create()
        {
            return View(new RoomViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoomViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var room = new Room
            {
                RoomCode = model.RoomCode,
                Area = model.Area,
                BaseRent = model.BaseRent,
                Status = RoomStatus.Trong
            };

            var (success, error) = await _roomService.CreateAsync(room);
            if (!success)
            {
                ModelState.AddModelError(nameof(model.RoomCode), error!);
                return View(model);
            }

            TempData["Success"] = "Đã thêm phòng.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var room = await _roomService.GetByIdAsync(id);
            if (room == null) return NotFound();

            var model = new RoomViewModel
            {
                Id = room.Id,
                RoomCode = room.RoomCode,
                Area = room.Area,
                BaseRent = room.BaseRent,
                Status = room.Status,
                CanChangeStatus = room.Status is RoomStatus.Trong or RoomStatus.DangSuaChua
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RoomViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (success, error) = await _roomService.UpdateAsync(
                model.Id, model.RoomCode, model.Area, model.BaseRent, model.Status);
            if (!success)
            {
                ModelState.AddModelError(nameof(model.RoomCode), error!);
                return View(model);
            }

            TempData["Success"] = "Đã lưu phòng.";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Retire(int id)
        {
            var (success, error) = await _roomService.RetireAsync(id);
            if (success) TempData["Success"] = "Đã ngừng sử dụng phòng. Hợp đồng và hóa đơn cũ vẫn giữ.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var (success, error) = await _roomService.RestoreAsync(id);
            if (success) TempData["Success"] = "Phòng đã dùng lại, đang ở trạng thái trống.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, error) = await _roomService.DeleteAsync(id);
            if (!success)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Details), new { id });
            }
            TempData["Success"] = "Đã xóa phòng.";
            return RedirectToAction(nameof(Index));
        }
    }
}