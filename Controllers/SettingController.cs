using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Helpers;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    public class SettingsController : Controller
    {
        private readonly ISystemSettingsService _settingsService;

        public SettingsController(ISystemSettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public async Task<IActionResult> Index()
        {
            var settings = await _settingsService.GetCurrentAsync();
            var model = new SystemSettingsViewModel
            {
                Id = settings.Id,
                ElectricityUnitPrice = settings.ElectricityUnitPrice,
                WaterUnitPrice = settings.WaterUnitPrice,
                FixedServiceFee = settings.FixedServiceFee,
                OwnerName = settings.OwnerName,
                OwnerPhone = settings.OwnerPhone,
                OwnerAddress = settings.OwnerAddress,
                BankBin = settings.BankBin,
                BankAccountNumber = settings.BankAccountNumber,
                BankAccountHolder = settings.BankAccountHolder
            };
            PopulateBankList();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SystemSettingsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                PopulateBankList();
                return View(model);
            }

            var settings = await _settingsService.GetCurrentAsync();
            settings.ElectricityUnitPrice = model.ElectricityUnitPrice;
            settings.WaterUnitPrice = model.WaterUnitPrice;
            settings.FixedServiceFee = model.FixedServiceFee;
            settings.OwnerName = model.OwnerName;
            settings.OwnerPhone = model.OwnerPhone;
            settings.OwnerAddress = model.OwnerAddress;
            settings.BankBin = model.BankBin;
            settings.BankAccountNumber = model.BankAccountNumber;
            settings.BankAccountHolder = model.BankAccountHolder;

            var (success, error) = await _settingsService.UpdateAsync(settings);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                PopulateBankList();
                return View(model);
            }

            TempData["Success"] = "Cập nhật cấu hình thành công.";
            return RedirectToAction(nameof(Index));
        }

        private void PopulateBankList()
        {
            ViewBag.Banks = VietQrBankList.Banks;
        }
    }
}