using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    // Danh mục dịch vụ, đơn giá theo ngày áp dụng (5.1.1, 5.1.2)
    public class ServiceController : Controller
    {
        private readonly IServiceTypeService _serviceTypeService;

        public ServiceController(IServiceTypeService serviceTypeService)
        {
            _serviceTypeService = serviceTypeService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _serviceTypeService.GetCatalogAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _serviceTypeService.GetDetailsAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }

        public IActionResult Create()
        {
            return View("Edit", new ServiceTypeInput { AutoAddToNewContracts = false });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _serviceTypeService.GetDetailsAsync(id);
            if (model == null) return NotFound();
            var t = model.Type;
            return View(new ServiceTypeInput
            {
                Id = t.Id,
                Name = t.Name,
                ChargeType = t.ChargeType,
                Unit = t.Unit,
                AutoAddToNewContracts = t.AutoAddToNewContracts,
                IsMetered = t.Meter.HasValue,
                Meter = t.Meter
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ServiceTypeInput input)
        {
            if (input.Id == 0 && input.Price == null)
                ModelState.AddModelError(nameof(input.Price), "Nhập đơn giá");
            if (!ModelState.IsValid) return View("Edit", input);

            var (id, error) = await _serviceTypeService.SaveAsync(input);
            if (id == null)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View("Edit", input);
            }
            TempData["Success"] = input.Id == 0 ? $"Đã thêm dịch vụ {input.Name.Trim()}." : "Đã lưu.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPrice(int id, [Bind(Prefix = "NewPrice")] ServicePriceInput input)
        {
            var (success, error) = await _serviceTypeService.AddPriceAsync(id, input);
            if (success)
                TempData["Success"] = input.EffectiveDate.Date > DateTime.Today
                    ? $"Đã ghi đơn giá mới, áp dụng từ {input.EffectiveDate:dd/MM/yyyy}. Hóa đơn đã lập không đổi."
                    : "Đã ghi đơn giá mới. Hóa đơn đã lập không đổi; hóa đơn chưa lập có ngày chốt chỉ số từ ngày áp dụng sẽ dùng giá mới.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), null, new { id }, "don-gia");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePrice(int id)
        {
            var (success, error, typeId) = await _serviceTypeService.DeletePriceAsync(id);
            if (typeId == null) return NotFound();
            if (success) TempData["Success"] = "Đã xóa mức giá chưa áp dụng.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), null, new { id = typeId }, "don-gia");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegistrationInput input)
        {
            var (success, error) = await _serviceTypeService.RegisterAsync(input);
            if (success) TempData["Success"] = "Đã thêm dịch vụ cho hợp đồng.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), null, new { id = input.ServiceTypeId }, "hop-dong-dung");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Stop(int id)
        {
            var (success, error) = await _serviceTypeService.SetActiveAsync(id, false);
            if (success) TempData["Success"] = "Đã ngừng dịch vụ. Các hợp đồng thôi dùng từ hôm nay.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restart(int id)
        {
            var (success, error) = await _serviceTypeService.SetActiveAsync(id, true);
            if (success) TempData["Success"] = "Đã dùng lại dịch vụ. Thêm lại cho từng hợp đồng cần dùng.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, error) = await _serviceTypeService.DeleteAsync(id);
            if (!success)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Details), new { id });
            }
            TempData["Success"] = "Đã xóa dịch vụ.";
            return RedirectToAction(nameof(Index));
        }
    }
}
