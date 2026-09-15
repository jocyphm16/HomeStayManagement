using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    public class ContractController : Controller
    {
        private readonly IContractService _contractService;
        private readonly IRoomService _roomService;
        private readonly ITenantService _tenantService;

        public ContractController(
            IContractService contractService,
            IRoomService roomService,
            ITenantService tenantService)
        {
            _contractService = contractService;
            _roomService = roomService;
            _tenantService = tenantService;
        }

        public async Task<IActionResult> Index()
        {
            var contracts = await _contractService.GetAllAsync();
            return View(contracts);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new ContractCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContractCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(model);
            }

            var (success, error, upfrontTotal) = await _contractService.CreateAsync(
                model.RoomId, model.TenantId, model.StartDate, model.EndDate, model.RentPrice);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                await PopulateDropdowns();
                return View(model);
            }

            TempData["Success"] = $"Tạo hợp đồng thành công. Số tiền thu ban đầu: {upfrontTotal:N0}đ " +
                                   $"(2 tháng tiền nhà + 1 tháng cọc)";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var contract = await _contractService.GetByIdAsync(id);
            if (contract == null) return NotFound();
            return View(contract);
        }

        public async Task<IActionResult> Renew(int id)
        {
            var contract = await _contractService.GetByIdAsync(id);
            if (contract == null) return NotFound();
            if (contract.Status != ContractStatus.Active)
            {
                TempData["Error"] = "Hợp đồng đã kết thúc, không thể gia hạn";
                return RedirectToAction(nameof(Details), new { id });
            }

            var model = new ContractRenewViewModel
            {
                ContractId = contract.Id,
                NewEndDate = (contract.EndDate ?? DateTime.Today).AddMonths(6),
                NewRentPrice = null
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Renew(ContractRenewViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (success, error) = await _contractService.RenewAsync(
                model.ContractId, model.NewEndDate, model.NewRentPrice);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(model);
            }

            TempData["Success"] = "Gia hạn hợp đồng thành công. Tiền cọc và tạm ứng giữ nguyên, không thay đổi.";
            return RedirectToAction(nameof(Details), new { id = model.ContractId });
        }

        // 🆕 Xác nhận KHÔNG gia hạn — từ đây, tạm ứng bắt đầu tự trừ vào hóa đơn tiếp theo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmNotRenewing(int id)
        {
            var (success, error) = await _contractService.ConfirmNotRenewingAsync(id);

            if (!success)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Đã xác nhận KHÔNG gia hạn. Tạm ứng sẽ được tự động trừ vào tiền phòng từ hóa đơn kỳ tiếp theo.";

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Terminate(int id)
        {
            var (success, error, refundAmount) = await _contractService.TerminateAsync(id);
            if (!success)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Details), new { id });
            }

            if (refundAmount >= 0)
            {
                TempData["Success"] = $"Đã trả phòng. Hoàn lại cho người thuê: {refundAmount:N0}đ";
            }
            else
            {
                TempData["Success"] = $"Đã trả phòng. Người thuê cần trả thêm: {Math.Abs(refundAmount!.Value):N0}đ (công nợ vượt tiền cọc + tạm ứng)";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns()
        {
            var rooms = await _roomService.GetAllAsync();
            ViewBag.Rooms = rooms
                .Where(r => r.Status == RoomStatus.Trong)
                .Select(r => new { r.Id, r.RoomCode })
                .ToList();

            var tenants = await _tenantService.GetAllAsync();
            ViewBag.Tenants = tenants
                .Select(t => new { t.Id, t.FullName })
                .ToList();
        }
    }
}