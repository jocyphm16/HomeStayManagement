using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class ContractService : IContractService
    {
        private readonly IContractRepository _contractRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly ITenantRepository _tenantRepository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceTypeRepository _serviceTypeRepository;

        public ContractService(
            IContractRepository contractRepository,
            IRoomRepository roomRepository,
            ITenantRepository tenantRepository,
            IInvoiceRepository invoiceRepository,
            IUnitOfWork unitOfWork,
            IServiceTypeRepository serviceTypeRepository)
        {
            _contractRepository = contractRepository;
            _roomRepository = roomRepository;
            _tenantRepository = tenantRepository;
            _invoiceRepository = invoiceRepository;
            _unitOfWork = unitOfWork;
            _serviceTypeRepository = serviceTypeRepository;
        }

        public async Task<List<Contract>> GetAllAsync() => await _contractRepository.GetAllAsync();

        public async Task<Contract?> GetByIdAsync(int id) => await _contractRepository.GetByIdAsync(id);

        public async Task<ContractDetailsViewModel?> GetDetailsAsync(int id)
        {
            var contract = await _contractRepository.GetByIdAsync(id);
            if (contract == null) return null;

            return new ContractDetailsViewModel
            {
                Contract = contract,
                UnpaidInvoices = await _invoiceRepository.GetUnpaidByContractIdAsync(id)
            };
        }

        public async Task<(int? ContractId, string? Error)> CreateAsync(ContractCreateViewModel input)
        {
            var room = await _roomRepository.GetByIdAsync(input.RoomId);
            if (room == null) return (null, "Phòng không tồn tại");
            if (room.Status != RoomStatus.Trong || await _contractRepository.GetActiveByRoomIdAsync(room.Id) != null)
                return (null, $"Phòng {room.RoomCode} không còn trống, hãy chọn phòng khác");

            var tenant = await _tenantRepository.GetByIdAsync(input.TenantId);
            if (tenant == null) return (null, "Khách thuê không tồn tại");
            // Người đứng tên phải có CCCD và số điện thoại (BR15, BR16)
            if (string.IsNullOrWhiteSpace(tenant.IdentityCardNumber) || string.IsNullOrWhiteSpace(tenant.Phone))
                return (null, $"Hồ sơ của {tenant.FullName} chưa có số CCCD hoặc số điện thoại. Bổ sung ở trang Khách thuê rồi lập hợp đồng");

            if (input.EndDate.HasValue && input.EndDate.Value.Date <= input.StartDate.Date)
                return (null, "Ngày hết hạn phải sau ngày bắt đầu");

            var contract = new Contract
            {
                RoomId = room.Id,
                TenantId = tenant.Id,
                StartDate = input.StartDate.Date,
                EndDate = input.EndDate?.Date,
                RentPrice = input.RentPrice,
                DepositAmount = input.DepositAmount,
                AdvanceAmount = input.AdvanceAmount
            };

            // Dịch vụ dùng chung cho mọi phòng được đăng ký luôn (5.1.3); sửa được ở trang hợp đồng
            foreach (var type in await _serviceTypeRepository.GetAllAsync(room.PropertyId))
                if (type.IsActive && type.AutoAddToNewContracts && !type.Meter.HasValue)
                    contract.Services.Add(new ServiceRegistration { ServiceTypeId = type.Id, StartDate = contract.StartDate });

            // Phòng chuyển sang đang thuê ngay, kể cả khi ngày bắt đầu ở tương lai (BR05)
            await _unitOfWork.InTransactionAsync(async () =>
            {
                await _contractRepository.AddAsync(contract);
                await _roomRepository.UpdateStatusAsync(room.Id, RoomStatus.DangThue);
            });
            return (contract.Id, null);
        }

        // Tiền cọc và tạm ứng giữ nguyên khi gia hạn (BR22)
        public async Task<(bool Success, string? Error)> RenewAsync(ContractRenewViewModel input)
        {
            var (contract, error) = await GetActiveAsync(input.ContractId);
            if (contract == null) return (false, error);

            var newEndDate = input.NewEndDate.Date;
            if (contract.EndDate.HasValue && newEndDate <= contract.EndDate.Value.Date)
                return (false, $"Ngày kết thúc mới phải sau ngày kết thúc hiện tại ({contract.EndDate.Value:dd/MM/yyyy})");
            if (newEndDate <= contract.StartDate.Date)
                return (false, "Ngày kết thúc mới phải sau ngày bắt đầu hợp đồng");

            var change = new ContractChange
            {
                Type = ContractChangeType.GiaHan,
                OldEndDate = contract.EndDate,
                NewEndDate = newEndDate,
                Note = Clean(input.Note)
            };
            SetNewRent(contract, change, input.NewRentPrice, input.RentEffectiveDate);

            contract.EndDate = newEndDate;
            contract.RenewalStatus = ContractRenewalStatus.Pending;
            contract.Changes.Add(change);
            await _contractRepository.UpdateAsync(contract);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> ChangeTermsAsync(ContractTermsViewModel input)
        {
            var (contract, error) = await GetActiveAsync(input.ContractId);
            if (contract == null) return (false, error);

            var change = new ContractChange { Type = ContractChangeType.DoiDieuKhoan, Note = Clean(input.Note) };
            SetNewRent(contract, change, input.NewRentPrice, input.RentEffectiveDate);

            if (input.NewDepositAmount.HasValue && input.NewDepositAmount != contract.DepositAmount)
            {
                change.OldDepositAmount = contract.DepositAmount;
                change.NewDepositAmount = input.NewDepositAmount;
                contract.DepositAmount = input.NewDepositAmount.Value;
            }

            if (change.NewRentPrice == null && change.NewDepositAmount == null)
                return (false, "Chưa có gì thay đổi so với hợp đồng hiện tại");

            contract.Changes.Add(change);
            await _contractRepository.UpdateAsync(contract);
            return (true, null);
        }

        // Từ đây, tạm ứng được trừ vào tiền phòng của các hóa đơn kế tiếp (BR19)
        public async Task<(bool Success, string? Error)> ConfirmNotRenewingAsync(int contractId)
        {
            var (contract, error) = await GetActiveAsync(contractId);
            if (contract == null) return (false, error);
            if (contract.RenewalStatus == ContractRenewalStatus.NotRenewing)
                return (false, "Hợp đồng này đã được xác nhận không gia hạn trước đó");

            contract.RenewalStatus = ContractRenewalStatus.NotRenewing;
            await _contractRepository.UpdateAsync(contract);
            return (true, null);
        }

        public async Task<(bool Success, string? Error, decimal? RefundAmount)> TerminateAsync(int contractId)
        {
            var (contract, error) = await GetActiveAsync(contractId);
            if (contract == null) return (false, error, null);

            var unpaid = await _invoiceRepository.GetUnpaidByContractIdAsync(contractId);
            // Tiền đền bù lấy từ biên bản trả phòng nếu đã lập (BR26)
            var compensation = contract.Handovers.FirstOrDefault(h => h.Type == HandoverType.TraPhong)?.CompensationTotal ?? 0;
            var refund = contract.DepositHeld + contract.AdvanceHeld - unpaid.Sum(i => i.TotalAmount - i.PaidAmount) - compensation;

            foreach (var (fund, held) in new[]
                     { (HeldMoneyFund.Coc, contract.DepositHeld), (HeldMoneyFund.TamUng, contract.AdvanceHeld) })
            {
                if (held == 0) continue;
                contract.HeldMoney.Add(new HeldMoneyEntry { Fund = fund, Kind = HeldMoneyKind.TraPhong, Amount = -held });
            }
            contract.Status = ContractStatus.Ended;
            contract.ActualEndDate = DateTime.Now;
            contract.CompensationAmount = compensation;
            contract.RefundAmount = refund;

            await _unitOfWork.InTransactionAsync(async () =>
            {
                await _contractRepository.UpdateAsync(contract);
                await _roomRepository.UpdateStatusAsync(contract.RoomId, RoomStatus.Trong);
            });
            return (true, null, refund);
        }

        private async Task<(Contract? Contract, string? Error)> GetActiveAsync(int id)
        {
            var contract = await _contractRepository.GetByIdAsync(id);
            if (contract == null) return (null, "Hợp đồng không tồn tại");
            return contract.Status == ContractStatus.Active ? (contract, null) : (null, "Hợp đồng đã kết thúc");
        }

        private static void SetNewRent(Contract contract, ContractChange change, decimal? newRent, DateTime? effectiveDate)
        {
            // Bỏ trống ngày thì lấy ngày liền sau thời hạn cũ, hoặc hôm nay nếu thời hạn cũ đã qua
            var date = effectiveDate?.Date
                       ?? (contract.EndDate?.Date >= DateTime.Today ? contract.EndDate.Value.Date.AddDays(1) : DateTime.Today);
            var firstMonth = date.Day == 1 ? date : new DateTime(date.Year, date.Month, 1).AddMonths(1);
            var oldRent = contract.RentPriceFor(firstMonth);
            if (newRent is not > 0 || newRent == oldRent) return;

            change.OldRentPrice = oldRent;
            change.NewRentPrice = newRent;
            change.RentEffectiveDate = date;
        }

        private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
    }
}
