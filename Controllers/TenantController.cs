using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    public class TenantController : Controller
    {
        private readonly ITenantService _tenantService;

        public TenantController(ITenantService tenantService)
        {
            _tenantService = tenantService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _tenantService.GetListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _tenantService.GetDetailsAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }

        // roomId: đang lập hợp đồng cho phòng này thì quay lại trang lập hợp đồng
        public IActionResult Create(int? roomId)
        {
            ViewBag.RoomId = roomId;
            return View(new TenantViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TenantViewModel model, int? roomId)
        {
            ViewBag.RoomId = roomId;
            var saved = await SaveAsync(model);
            if (saved == null) return View(model);

            TempData["Success"] = $"Đã thêm {saved.FullName}.";
            return roomId.HasValue
                ? RedirectToAction("Create", "Contract", new { roomId, tenantId = saved.Id })
                : RedirectToAction(nameof(Details), new { id = saved.Id });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var tenant = await _tenantService.GetByIdAsync(id);
            if (tenant == null) return NotFound();

            return View(new TenantViewModel
            {
                Id = tenant.Id,
                FullName = tenant.FullName,
                Phone = tenant.Phone,
                IdentityCardNumber = tenant.IdentityCardNumber
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TenantViewModel model)
        {
            var saved = await SaveAsync(model);
            if (saved == null) return View(model);

            TempData["Success"] = "Đã lưu thông tin khách. Hợp đồng và hóa đơn đã lập không đổi.";
            return RedirectToAction(nameof(Details), new { id = saved.Id });
        }

        private async Task<Models.Entities.Tenant?> SaveAsync(TenantViewModel model)
        {
            if (!ModelState.IsValid) return null;

            var (saved, error, duplicate) = await _tenantService.SaveAsync(model);
            if (error != null) ModelState.AddModelError(string.Empty, error);
            model.Duplicate = duplicate;
            return saved;
        }
    }
}
