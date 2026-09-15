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
            var rooms = await _roomService.GetAllAsync();
            return View(rooms);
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

            TempData["Success"] = "Thêm phòng thành công";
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
                Status = room.Status
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RoomViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var room = await _roomService.GetByIdAsync(model.Id);
            if (room == null) return NotFound();

            room.RoomCode = model.RoomCode;
            room.Area = model.Area;
            room.BaseRent = model.BaseRent;
            room.Status = model.Status;

            var (success, error) = await _roomService.UpdateAsync(room);
            if (!success)
            {
                ModelState.AddModelError(nameof(model.RoomCode), error!);
                return View(model);
            }

            TempData["Success"] = "Cập nhật phòng thành công";
            return RedirectToAction(nameof(Index));
        }
    }
}