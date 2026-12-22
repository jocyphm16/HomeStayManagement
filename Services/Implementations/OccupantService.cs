using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class OccupantService : IOccupantService
    {
        private readonly IContractRepository _contractRepository;
        private readonly ITenantRepository _tenantRepository;

        public OccupantService(IContractRepository contractRepository, ITenantRepository tenantRepository)
        {
            _contractRepository = contractRepository;
            _tenantRepository = tenantRepository;
        }

        public async Task<ContractOccupant?> GetByIdAsync(int id) => await _contractRepository.GetOccupantAsync(id);

        public async Task<(bool Success, string? Error)> AddAsync(OccupantAddViewModel input)
        {
            var contract = await _contractRepository.GetByIdAsync(input.ContractId);
            if (contract == null) return (false, "Hợp đồng không tồn tại");
            if (contract.Status != ContractStatus.Active) return (false, "Hợp đồng đã kết thúc");
            if (input.MoveInDate.Date < contract.StartDate.Date)
                return (false, $"Ngày đến không được trước ngày bắt đầu hợp đồng ({contract.StartDate:dd/MM/yyyy})");

            Tenant? tenant;
            if (input.TenantId > 0)
            {
                tenant = await _tenantRepository.GetByIdAsync(input.TenantId.Value);
                if (tenant == null) return (false, "Khách không tồn tại");
                if (tenant.Id == contract.TenantId) return (false, $"{tenant.FullName} đang đứng tên hợp đồng này");
                if (contract.Occupants.Any(o => o.TenantId == tenant.Id && o.IsPresentOn(input.MoveInDate)))
                    return (false, $"{tenant.FullName} đã có trong danh sách người ở");
            }
            else
            {
                if (string.IsNullOrWhiteSpace(input.FullName)) return (false, "Nhập họ tên người ở cùng, hoặc chọn người đã có hồ sơ");
                if (!string.IsNullOrWhiteSpace(input.IdentityCardNumber)
                    && await _tenantRepository.GetByIdentityNumberAsync(input.IdentityCardNumber) is { } existing)
                    return (false, $"Số CCCD này là của {existing.FullName}, đã có hồ sơ. Chọn ở ô Người đã có hồ sơ");

                tenant = new Tenant
                {
                    FullName = input.FullName.Trim(),
                    Phone = input.Phone?.Trim() ?? "",
                    IdentityCardNumber = string.IsNullOrWhiteSpace(input.IdentityCardNumber) ? null : input.IdentityCardNumber.Trim()
                };
            }

            contract.Occupants.Add(new ContractOccupant { Tenant = tenant, MoveInDate = input.MoveInDate.Date });
            await _contractRepository.UpdateAsync(contract);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> UpdateDatesAsync(int id, DateTime moveInDate, DateTime? moveOutDate)
        {
            var occupant = await _contractRepository.GetOccupantAsync(id);
            if (occupant == null) return (false, "Không tìm thấy người ở cùng");
            if (moveInDate.Date < occupant.Contract!.StartDate.Date)
                return (false, $"Ngày đến không được trước ngày bắt đầu hợp đồng ({occupant.Contract.StartDate:dd/MM/yyyy})");
            if (moveOutDate?.Date < moveInDate.Date) return (false, "Ngày đi không được trước ngày đến");

            occupant.MoveInDate = moveInDate.Date;
            occupant.MoveOutDate = moveOutDate?.Date;
            await _contractRepository.UpdateAsync(occupant.Contract);
            return (true, null);
        }
    }
}
