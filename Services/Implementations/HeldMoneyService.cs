using NhaTroManagement.Helpers;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class HeldMoneyService : IHeldMoneyService
    {
        private readonly IContractRepository _contractRepository;

        public HeldMoneyService(IContractRepository contractRepository)
        {
            _contractRepository = contractRepository;
        }

        public async Task<(bool Success, string? Error)> CollectAsync(HeldMoneyInput input)
        {
            var contract = await _contractRepository.GetByIdAsync(input.ContractId);
            if (contract == null) return (false, "Hợp đồng không tồn tại");
            if (contract.Status != ContractStatus.Active) return (false, "Hợp đồng đã kết thúc");

            if (input.Deposit < 0 || input.Advance < 0 || input.Deposit + input.Advance <= 0)
                return (false, "Nhập số tiền đã nhận, lớn hơn 0");
            if (input.Date.Date > DateTime.Today) return (false, "Ngày nhận tiền không được ở tương lai");

            if (input.Advance > 0 && contract.RenewalStatus == ContractRenewalStatus.NotRenewing)
                return (false, "Khách đã báo không gia hạn, tạm ứng đang được trừ dần nên không thu thêm");

            // Không cho ghi vượt mức thỏa thuận: thường là gõ thừa số 0
            if (contract.DepositHeld + input.Deposit > contract.DepositAmount)
                return (false, $"Tiền cọc chỉ ghi thêm được tối đa {Math.Max(0, contract.DepositAmount - contract.DepositHeld):N0}đ");
            if (contract.AdvanceHeld + input.Advance > contract.AdvanceAmount)
                return (false, $"Tạm ứng chỉ ghi thêm được tối đa {Math.Max(0, contract.AdvanceAmount - contract.AdvanceHeld):N0}đ");

            var code = input.Method == PaymentMethod.ChuyenKhoan ? TransactionCode.Normalize(input.TransactionCode) : null;
            if (input.Method == PaymentMethod.ChuyenKhoan)
            {
                if (string.IsNullOrEmpty(code)) return (false, "Chuyển khoản phải có mã giao dịch");
                if (await _contractRepository.TransactionCodeExistsAsync(code))
                    return (false, $"Mã giao dịch {code} đã được ghi trước đó");
            }

            foreach (var (fund, amount) in new[] { (HeldMoneyFund.Coc, input.Deposit), (HeldMoneyFund.TamUng, input.Advance) })
            {
                if (amount == 0) continue;
                contract.HeldMoney.Add(new HeldMoneyEntry
                {
                    Fund = fund,
                    Kind = HeldMoneyKind.Thu,
                    Amount = amount,
                    Date = input.Date.Date,
                    Method = input.Method,
                    TransactionCode = code,
                    Note = string.IsNullOrWhiteSpace(input.Note) ? null : input.Note.Trim()
                });
            }
            await _contractRepository.UpdateAsync(contract);
            return (true, null);
        }

        public async Task<(bool Success, string? Error, int? ContractId)> CancelAsync(int entryId, string? reason)
        {
            var entry = await _contractRepository.GetHeldMoneyAsync(entryId);
            if (entry == null) return (false, "Không tìm thấy khoản này", null);

            var contract = (await _contractRepository.GetByIdAsync(entry.ContractId))!;
            if (contract.Status != ContractStatus.Active) return (false, "Hợp đồng đã kết thúc, không hủy được khoản thu", contract.Id);
            if (entry.CancelledAt != null) return (false, "Khoản này đã hủy trước đó", contract.Id);
            if (entry.Kind is not (HeldMoneyKind.Thu or HeldMoneyKind.DieuChinh))
                return (false, "Khoản này do phần mềm tự ghi, không hủy riêng được", contract.Id);
            if (string.IsNullOrWhiteSpace(reason)) return (false, "Nhập lý do hủy", contract.Id);

            var held = entry.Fund == HeldMoneyFund.Coc ? contract.DepositHeld : contract.AdvanceHeld;
            if (held - entry.Amount < 0)
                return (false, "Một phần tiền này đã trừ vào hóa đơn. Hủy hóa đơn đó trước", contract.Id);

            entry.CancelledAt = DateTime.Now;
            entry.CancelReason = reason.Trim();
            await _contractRepository.UpdateAsync(contract);
            return (true, null, contract.Id);
        }
    }
}
