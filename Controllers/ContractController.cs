using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Helpers;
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
        private readonly IHeldMoneyService _heldMoneyService;
        private readonly IOccupantService _occupantService;
        private readonly IPropertyService _propertyService;
        private readonly IHandoverService _handoverService;
        private readonly IServiceTypeService _serviceTypeService;

        public ContractController(
            IContractService contractService,
            IRoomService roomService,
            ITenantService tenantService,
            IHeldMoneyService heldMoneyService,
            IOccupantService occupantService,
            IPropertyService propertyService,
            IHandoverService handoverService,
            IServiceTypeService serviceTypeService)
        {
            _contractService = contractService;
            _roomService = roomService;
            _tenantService = tenantService;
            _heldMoneyService = heldMoneyService;
            _occupantService = occupantService;
            _propertyService = propertyService;
            _handoverService = handoverService;
            _serviceTypeService = serviceTypeService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _contractService.GetAllAsync());
        }

        public async Task<IActionResult> Create(int? roomId, int? tenantId)
        {
            await PopulateDropdowns();
            var model = new ContractCreateViewModel
            {
                RoomId = roomId ?? 0,
                TenantId = tenantId ?? 0,
                EndDate = DateTime.Today.AddYears(1)
            };
            // Mặc định 1 tháng cọc và 2 tháng tạm ứng, sửa được (BR18)
            if (roomId.HasValue && await _roomService.GetByIdAsync(roomId.Value) is { } room)
            {
                model.RentPrice = room.BaseRent;
                model.DepositAmount = room.BaseRent;
                model.AdvanceAmount = room.BaseRent * 2;
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContractCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var (contractId, error) = await _contractService.CreateAsync(model);
                if (contractId.HasValue)
                {
                    TempData["Success"] = "Đã lập hợp đồng. Tiếp theo: lập biên bản nhận phòng, và ghi tiền cọc, tạm ứng khi khách nộp.";
                    return RedirectToAction(nameof(Details), new { id = contractId });
                }
                ModelState.AddModelError(string.Empty, error!);
            }

            await PopulateDropdowns();
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _contractService.GetDetailsAsync(id);
            if (model == null) return NotFound();
            ViewBag.ServiceTypes = await _serviceTypeService.GetActiveAsync();
            return View(model);
        }

        // Đăng ký, ngừng dịch vụ cho hợp đồng (5.1.3)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddService(RegistrationInput input)
        {
            var (success, error) = await _serviceTypeService.RegisterAsync(input);
            if (success) TempData["Success"] = "Đã thêm dịch vụ. Tính từ hóa đơn có ngày chốt chỉ số sau ngày bắt đầu dùng.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), null, new { id = input.ContractId }, "dich-vu");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EndService(int id, DateTime? endDate)
        {
            var (success, error, contractId) = await _serviceTypeService.EndRegistrationAsync(id, endDate);
            if (contractId == null) return NotFound();
            if (success) TempData["Success"] = "Đã ngừng dịch vụ cho hợp đồng này.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), null, new { id = contractId }, "dich-vu");
        }

        // Bản in để hai bên ký (4.1.3)
        public async Task<IActionResult> Print(int id)
        {
            var contract = await _contractService.GetByIdAsync(id);
            if (contract == null) return NotFound();

            var pdf = ContractPdfGenerator.Generate(contract, await _propertyService.GetCurrentAsync(), await _serviceTypeService.GetActiveAsync());
            return File(pdf, "application/pdf", $"HopDong_{contract.Room?.RoomCode}_{contract.StartDate:yyyyMMdd}.pdf");
        }

        // Biên bản nhận phòng, trả phòng (4.4.1)
        public async Task<IActionResult> Handover(int id, HandoverType type)
        {
            var model = await _handoverService.PrepareAsync(id, type);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Handover(HandoverFormViewModel input)
        {
            if (ModelState.IsValid)
            {
                var (success, error) = await _handoverService.SaveAsync(input);
                if (success)
                {
                    TempData["Success"] = input.Type == HandoverType.NhanPhong
                        ? "Đã lưu biên bản nhận phòng."
                        : "Đã lưu biên bản trả phòng. Tiền đền bù được trừ khi làm trả phòng.";
                    return RedirectToAction(nameof(Details), null, new { id = input.ContractId }, "ban-giao");
                }
                ModelState.AddModelError(string.Empty, error!);
            }

            var model = await _handoverService.PrepareAsync(input.ContractId, input.Type);
            if (model == null) return NotFound();
            // Giữ lại những gì người dùng vừa nhập
            model.Date = input.Date;
            model.ElectricityIndex = input.ElectricityIndex;
            model.WaterIndex = input.WaterIndex;
            model.Note = input.Note;
            foreach (var item in model.Items)
            {
                var typed = input.Items.FirstOrDefault(i => i.AssetId == item.AssetId);
                if (typed == null) continue;
                item.Condition = typed.Condition;
                item.AffectedQuantity = typed.AffectedQuantity;
                item.TenantAtFault = typed.TenantAtFault;
                item.Compensation = typed.Compensation;
                item.Note = typed.Note;
            }
            return View(model);
        }

        public async Task<IActionResult> HandoverPrint(int id, HandoverType type)
        {
            var contract = await _contractService.GetByIdAsync(id);
            var handover = contract?.Handovers.FirstOrDefault(h => h.Type == type);
            if (handover == null) return NotFound();

            // Nước tính theo người thì biên bản không in dòng chỉ số nước (CR-09)
            var showWater = handover.WaterIndex.HasValue || await _handoverService.IsWaterMeteredOnAsync(handover.Date);
            var pdf = HandoverPdfGenerator.Generate(contract!, handover, await _propertyService.GetCurrentAsync(), showWater);
            var name = type == HandoverType.NhanPhong ? "NhanPhong" : "TraPhong";
            return File(pdf, "application/pdf", $"BienBan{name}_{contract!.Room?.RoomCode}_{handover.Date:yyyyMMdd}.pdf");
        }

        public async Task<IActionResult> Renew(int id)
        {
            var contract = await _contractService.GetByIdAsync(id);
            if (contract == null) return NotFound();
            if (contract.Status != ContractStatus.Active) return Ended(id);

            return View(new ContractRenewViewModel
            {
                ContractId = id,
                NewEndDate = (contract.EndDate ?? DateTime.Today).AddYears(1),
                Contract = contract
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Renew(ContractRenewViewModel model)
        {
            if (ModelState.IsValid)
            {
                var (success, error) = await _contractService.RenewAsync(model);
                if (success)
                {
                    TempData["Success"] = "Đã gia hạn hợp đồng. Tiền cọc và tạm ứng giữ nguyên.";
                    return RedirectToAction(nameof(Details), new { id = model.ContractId });
                }
                ModelState.AddModelError(string.Empty, error!);
            }

            model.Contract = await _contractService.GetByIdAsync(model.ContractId);
            return model.Contract == null ? NotFound() : View(model);
        }

        // Đổi giá thuê hoặc mức cọc khi hai bên thỏa thuận lại (4.3.4)
        public async Task<IActionResult> Terms(int id)
        {
            var contract = await _contractService.GetByIdAsync(id);
            if (contract == null) return NotFound();
            if (contract.Status != ContractStatus.Active) return Ended(id);

            return View(new ContractTermsViewModel
            {
                ContractId = id,
                NewRentPrice = contract.CurrentRentPrice,
                NewDepositAmount = contract.DepositAmount,
                RentEffectiveDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(1),
                Contract = contract
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Terms(ContractTermsViewModel model)
        {
            if (ModelState.IsValid)
            {
                var (success, error) = await _contractService.ChangeTermsAsync(model);
                if (success)
                {
                    TempData["Success"] = "Đã lưu thay đổi. Hóa đơn đã lập không đổi.";
                    return RedirectToAction(nameof(Details), new { id = model.ContractId });
                }
                ModelState.AddModelError(string.Empty, error!);
            }

            model.Contract = await _contractService.GetByIdAsync(model.ContractId);
            return model.Contract == null ? NotFound() : View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Collect(HeldMoneyInput model)
        {
            var (success, error) = ModelState.IsValid
                ? await _heldMoneyService.CollectAsync(model)
                : (false, ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage);

            if (success) TempData["Success"] = "Đã ghi tiền khách nộp.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), null, new { id = model.ContractId }, "tien-giu");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelHeld(int id, string? reason)
        {
            var (success, error, contractId) = await _heldMoneyService.CancelAsync(id, reason);
            if (contractId == null) return NotFound();

            if (success) TempData["Success"] = "Đã hủy khoản ghi nhầm. Số tiền đang giữ đã tính lại.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Details), null, new { id = contractId }, "so-tien-giu");
        }

        public async Task<IActionResult> AddOccupant(int id)
        {
            var contract = await _contractService.GetByIdAsync(id);
            if (contract == null) return NotFound();
            if (contract.Status != ContractStatus.Active) return Ended(id);

            var model = new OccupantAddViewModel { ContractId = id };
            await FillOccupantForm(model, contract);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOccupant(OccupantAddViewModel model)
        {
            if (ModelState.IsValid)
            {
                var (success, error) = await _occupantService.AddAsync(model);
                if (success)
                {
                    TempData["Success"] = "Đã thêm người ở cùng.";
                    return RedirectToAction(nameof(Details), null, new { id = model.ContractId }, "nguoi-o");
                }
                ModelState.AddModelError(string.Empty, error!);
            }

            var contract = await _contractService.GetByIdAsync(model.ContractId);
            if (contract == null) return NotFound();
            await FillOccupantForm(model, contract);
            return View(model);
        }

        public async Task<IActionResult> EditOccupant(int id)
        {
            var occupant = await _occupantService.GetByIdAsync(id);
            if (occupant == null) return NotFound();

            return View(new OccupantDatesViewModel
            {
                Id = id,
                MoveInDate = occupant.MoveInDate,
                MoveOutDate = occupant.MoveOutDate ?? (occupant.Contract?.Status == ContractStatus.Active ? null : occupant.Contract?.ActualEndDate),
                Occupant = occupant
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditOccupant(OccupantDatesViewModel model)
        {
            var occupant = await _occupantService.GetByIdAsync(model.Id);
            if (occupant == null) return NotFound();

            if (ModelState.IsValid)
            {
                var (success, error) = await _occupantService.UpdateDatesAsync(model.Id, model.MoveInDate, model.MoveOutDate);
                if (success)
                {
                    TempData["Success"] = model.MoveOutDate.HasValue ? $"Đã ghi ngày đi của {occupant.Tenant?.FullName}." : "Đã lưu.";
                    return RedirectToAction(nameof(Details), null, new { id = occupant.ContractId }, "nguoi-o");
                }
                ModelState.AddModelError(string.Empty, error!);
            }

            model.Occupant = occupant;
            return View(model);
        }

        // Xác nhận khách không gia hạn: từ đây tạm ứng trừ dần vào hóa đơn kế tiếp
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmNotRenewing(int id)
        {
            var (success, error) = await _contractService.ConfirmNotRenewingAsync(id);

            if (!success)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Đã ghi khách không gia hạn. Từ hóa đơn kế tiếp, tạm ứng được trừ vào tiền phòng.";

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

            var contract = await _contractService.GetByIdAsync(id);
            var deducted = contract?.CompensationAmount > 0 ? $" Đã trừ {contract.CompensationAmount:N0}đ tiền đền bù." : "";
            TempData["Success"] = (refundAmount >= 0
                ? $"Đã trả phòng. Trả lại khách {refundAmount:N0}đ."
                : $"Đã trả phòng. Khách phải trả thêm {Math.Abs(refundAmount!.Value):N0}đ vì nợ và tiền đền nhiều hơn cọc và tạm ứng.") + deducted;
            return RedirectToAction(nameof(Details), new { id });
        }

        private IActionResult Ended(int id)
        {
            TempData["Error"] = "Hợp đồng đã kết thúc";
            return RedirectToAction(nameof(Details), new { id });
        }

        private async Task FillOccupantForm(OccupantAddViewModel model, Contract contract)
        {
            model.Contract = contract;
            var living = contract.Occupants.Where(o => o.IsPresentOn(DateTime.Today)).Select(o => o.TenantId).ToHashSet();
            model.Tenants = (await _tenantService.GetAllAsync())
                .Where(t => t.Id != contract.TenantId && !living.Contains(t.Id))
                .ToList();
        }

        private async Task PopulateDropdowns()
        {
            var rooms = await _roomService.GetAllAsync();
            ViewBag.Rooms = rooms.Where(r => r.Status == RoomStatus.Trong).ToList();
            ViewBag.Tenants = await _tenantService.GetAllAsync();
        }
    }
}
