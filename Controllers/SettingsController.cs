using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Helpers;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    public class SettingsController : Controller
    {
        private readonly IPropertyService _propertyService;

        public SettingsController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        public async Task<IActionResult> Index()
        {
            var property = await _propertyService.GetCurrentAsync();
            var model = new PropertyViewModel
            {
                Id = property.Id,
                Name = property.Name,
                OwnerName = property.OwnerName,
                OwnerPhone = property.OwnerPhone,
                Address = property.Address,
                BankBin = property.BankBin,
                BankAccountNumber = property.BankAccountNumber,
                BankAccountHolder = property.BankAccountHolder
            };
            PopulateBankList();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(PropertyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                PopulateBankList();
                return View(model);
            }

            var property = await _propertyService.GetCurrentAsync();
            property.Name = model.Name.Trim();
            property.OwnerName = model.OwnerName;
            property.OwnerPhone = model.OwnerPhone;
            property.Address = model.Address;
            property.BankBin = model.BankBin;
            property.BankAccountNumber = model.BankAccountNumber;
            property.BankAccountHolder = model.BankAccountHolder;

            var (success, error) = await _propertyService.UpdateAsync(property);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                PopulateBankList();
                return View(model);
            }

            TempData["Success"] = "Đã lưu cấu hình.";
            return RedirectToAction(nameof(Index));
        }

        private void PopulateBankList()
        {
            ViewBag.Banks = VietQrBankList.Banks;
        }
    }
}