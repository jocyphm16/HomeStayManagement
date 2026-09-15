using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Models.Entities;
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
            var tenants = await _tenantService.GetAllAsync();
            return View(tenants);
        }

        public IActionResult Create()
        {
            return View(new TenantViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TenantViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var tenant = new Tenant
            {
                FullName = model.FullName,
                Phone = model.Phone,
                IdentityCardNumber = model.IdentityCardNumber
            };

            await _tenantService.CreateAsync(tenant);
            TempData["Success"] = "Thêm người thuê thành công";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var tenant = await _tenantService.GetByIdAsync(id);
            if (tenant == null) return NotFound();

            var model = new TenantViewModel
            {
                Id = tenant.Id,
                FullName = tenant.FullName,
                Phone = tenant.Phone,
                IdentityCardNumber = tenant.IdentityCardNumber
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TenantViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var tenant = await _tenantService.GetByIdAsync(model.Id);
            if (tenant == null) return NotFound();

            tenant.FullName = model.FullName;
            tenant.Phone = model.Phone;
            tenant.IdentityCardNumber = model.IdentityCardNumber;

            await _tenantService.UpdateAsync(tenant);
            TempData["Success"] = "Cập nhật người thuê thành công";
            return RedirectToAction(nameof(Index));
        }
    }
}