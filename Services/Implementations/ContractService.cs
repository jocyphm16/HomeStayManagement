using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class ContractService : IContractService
    {
        private readonly IContractRepository _contractRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IInvoiceRepository _invoiceRepository;

        public ContractService(
            IContractRepository contractRepository,
            IRoomRepository roomRepository,
            IInvoiceRepository invoiceRepository)
        {
            _contractRepository = contractRepository;
            _roomRepository = roomRepository;
            _invoiceRepository = invoiceRepository;
        }

        public async Task<List<Contract>> GetAllAsync() => await _contractRepository.GetAllAsync();

        public async Task<Contract?> GetByIdAsync(int id) => await _contractRepository.GetByIdAsync(id);

        public async Task<(bool Success, string? Error, decimal? UpfrontTotal)> CreateAsync(
            int roomId, int tenantId, DateTime startDate, DateTime? endDate, decimal rentPrice)
        {
            var room = await _roomRepository.GetByIdAsync(roomId);
            if (room == null)
                return (false, "Phòng không tồn tại", null);

            if (room.Status != RoomStatus.Trong)
                return (false, "Phòng này hiện không ở trạng thái Trống", null);

            var existingActive = await _contractRepository.GetActiveByRoomIdAsync(roomId);
            if (existingActive != null)
                return (false, "Phòng đã có hợp đồng đang hoạt động", null);

            // BR-04: Thu 3 tháng = 1 tháng cọc + 2 tháng tiền nhà trả trước (tạm ứng)
            // Tạm ứng này KHÔNG tự động trừ vào hóa đơn hàng tháng nữa (xem InvoiceService).
            // Chỉ được trừ khi hợp đồng được xác nhận KHÔNG gia hạn.
            var depositAmount = rentPrice;
            var advanceBalance = rentPrice * 2;
            var upfrontTotal = depositAmount + advanceBalance;

            var contract = new Contract
            {
                RoomId = roomId,
                TenantId = tenantId,
                StartDate = startDate,
                EndDate = endDate,
                RentPrice = rentPrice,
                DepositAmount = depositAmount,
                AdvanceBalance = advanceBalance,
                Status = ContractStatus.Active,
                RenewalStatus = ContractRenewalStatus.Pending
            };

            await _contractRepository.AddAsync(contract);
            await _roomRepository.UpdateStatusAsync(roomId, RoomStatus.DangThue);

            return (true, null, upfrontTotal);
        }

        // Gia hạn: đổi EndDate (và giá thuê nếu muốn). AdvanceBalance/DepositAmount GIỮ NGUYÊN.
        // Reset RenewalStatus về Pending để chu kỳ cảnh báo 30 ngày tiếp theo hoạt động lại từ đầu.
        public async Task<(bool Success, string? Error)> RenewAsync(
            int contractId, DateTime newEndDate, decimal? newRentPrice)
        {
            var contract = await _contractRepository.GetByIdAsync(contractId);
            if (contract == null)
                return (false, "Hợp đồng không tồn tại");

            if (contract.Status != ContractStatus.Active)
                return (false, "Chỉ có thể gia hạn hợp đồng đang hoạt động");

            if (contract.EndDate.HasValue && newEndDate <= contract.EndDate.Value)
                return (false, $"Ngày kết thúc mới phải sau ngày kết thúc hiện tại ({contract.EndDate.Value:dd/MM/yyyy})");

            contract.EndDate = newEndDate;
            contract.RenewalStatus = ContractRenewalStatus.Pending; // reset cho chu kỳ cảnh báo tiếp theo

            if (newRentPrice.HasValue && newRentPrice.Value > 0)
            {
                contract.RentPrice = newRentPrice.Value;
            }

            await _contractRepository.UpdateAsync(contract);
            return (true, null);
        }

        // 🆕 Xác nhận KHÔNG gia hạn: từ giờ, các hóa đơn tiếp theo sẽ tự động trừ AdvanceBalance vào tiền phòng
        public async Task<(bool Success, string? Error)> ConfirmNotRenewingAsync(int contractId)
        {
            var contract = await _contractRepository.GetByIdAsync(contractId);
            if (contract == null)
                return (false, "Hợp đồng không tồn tại");

            if (contract.Status != ContractStatus.Active)
                return (false, "Hợp đồng không còn hoạt động");

            if (contract.RenewalStatus == ContractRenewalStatus.NotRenewing)
                return (false, "Hợp đồng này đã được xác nhận không gia hạn trước đó");

            contract.RenewalStatus = ContractRenewalStatus.NotRenewing;
            await _contractRepository.UpdateAsync(contract);

            return (true, null);
        }

        public async Task<(bool Success, string? Error, decimal? RefundAmount)> TerminateAsync(int contractId)
        {
            var contract = await _contractRepository.GetByIdAsync(contractId);
            if (contract == null)
                return (false, "Hợp đồng không tồn tại", null);

            if (contract.Status != ContractStatus.Active)
                return (false, "Hợp đồng này đã kết thúc trước đó", null);

            var outstandingDebt = await GetOutstandingDebtAsync(contractId);

            // 🆕 An toàn dự phòng: nếu AdvanceBalance chưa kịp trừ hết qua hóa đơn
            // (VD: khách rời đi đột ngột trước khi có hóa đơn kỳ cuối), phần còn dư
            // được cộng luôn vào tiền hoàn trả — đảm bảo không mất tiền của người thuê.
            decimal refundAmount = contract.DepositAmount + contract.AdvanceBalance - outstandingDebt;

            contract.Status = ContractStatus.Ended;
            contract.ActualEndDate = DateTime.Now;
            contract.AdvanceBalance = 0; // đã tất toán, đưa về 0 để tránh nhầm lẫn dữ liệu về sau
            await _contractRepository.UpdateAsync(contract);

            await _roomRepository.UpdateStatusAsync(contract.RoomId, RoomStatus.Trong);

            return (true, null, refundAmount);
        }

        public async Task<decimal> GetOutstandingDebtAsync(int contractId)
        {
            var unpaidInvoices = await _invoiceRepository.GetUnpaidByContractIdAsync(contractId);
            return unpaidInvoices.Sum(i => i.TotalAmount - i.PaidAmount);
        }
    }
}