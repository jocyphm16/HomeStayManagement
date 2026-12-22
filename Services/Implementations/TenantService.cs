using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class TenantService : ITenantService
    {
        private readonly ITenantRepository _tenantRepository;
        private readonly IContractRepository _contractRepository;
        private readonly IInvoiceRepository _invoiceRepository;

        public TenantService(
            ITenantRepository tenantRepository,
            IContractRepository contractRepository,
            IInvoiceRepository invoiceRepository)
        {
            _tenantRepository = tenantRepository;
            _contractRepository = contractRepository;
            _invoiceRepository = invoiceRepository;
        }

        // Khách đang thuê đứng trước, rồi theo tên
        public async Task<List<TenantListItem>> GetListAsync()
        {
            var tenants = await _tenantRepository.GetAllAsync();
            var active = (await _contractRepository.GetAllAsync()).Where(c => c.Status == ContractStatus.Active).ToList();
            var unpaid = await _invoiceRepository.GetAllUnpaidAsync();

            return tenants
                .Select(tenant => new TenantListItem
                {
                    Tenant = tenant,
                    Contract = active.FirstOrDefault(c => c.TenantId == tenant.Id),
                    LivingWith = active.FirstOrDefault(c => c.Occupants.Any(o => o.TenantId == tenant.Id && o.IsPresentOn(DateTime.Today))),
                    Debt = unpaid.Where(i => i.Contract?.TenantId == tenant.Id).Sum(i => i.TotalAmount - i.PaidAmount)
                })
                .OrderBy(t => t.Room == null)
                .ThenBy(t => t.Room?.RoomCode)
                .ThenBy(t => t.Contract == null)
                .ThenBy(t => t.Tenant.FullName, StringComparer.CurrentCulture)
                .ToList();
        }

        public async Task<TenantDetailsViewModel?> GetDetailsAsync(int id)
        {
            var tenant = await _tenantRepository.GetByIdAsync(id);
            if (tenant == null) return null;

            var all = await _contractRepository.GetAllAsync();
            var contracts = all
                .Where(c => c.TenantId == id)
                .OrderByDescending(c => c.StartDate)
                .ToList();
            var unpaid = (await _invoiceRepository.GetAllUnpaidAsync()).Where(i => i.Contract?.TenantId == id).ToList();

            return new TenantDetailsViewModel
            {
                Tenant = tenant,
                Contracts = contracts,
                Stays = all.SelectMany(c => c.Occupants).Where(o => o.TenantId == id).OrderByDescending(o => o.MoveInDate).ToList(),
                LivingWith = all.FirstOrDefault(c => c.Status == ContractStatus.Active
                                                     && c.Occupants.Any(o => o.TenantId == id && o.IsPresentOn(DateTime.Today))),
                Contract = contracts.FirstOrDefault(c => c.Status == ContractStatus.Active),
                UnpaidInvoices = unpaid,
                Debt = unpaid.Sum(i => i.TotalAmount - i.PaidAmount)
            };
        }

        public async Task<List<Tenant>> GetAllAsync() => await _tenantRepository.GetAllAsync();

        public async Task<Tenant?> GetByIdAsync(int id) => await _tenantRepository.GetByIdAsync(id);

        public async Task<(Tenant? Saved, string? Error, Tenant? Duplicate)> SaveAsync(TenantViewModel input)
        {
            var isNew = input.Id == 0;
            var tenant = isNew ? new Tenant() : await _tenantRepository.GetByIdAsync(input.Id);
            if (tenant == null) return (null, "Khách thuê không tồn tại", null);

            var number = string.IsNullOrWhiteSpace(input.IdentityCardNumber) ? null : input.IdentityCardNumber.Trim();
            var phone = input.Phone?.Trim() ?? "";

            // Người ở cùng, ví dụ trẻ nhỏ, có thể chưa có điện thoại. Người đứng tên thì phải có đủ (BR15, BR16).
            var hasSigned = !isNew && await _contractRepository.HasSignedAsync(tenant.Id);
            if (phone == "" && (isNew || hasSigned)) return (null, "Vui lòng nhập số điện thoại", null);
            if (number == null && hasSigned) return (null, "Khách đang hoặc đã đứng tên hợp đồng nên phải có số CCCD", null);

            if (number != null && !input.AllowDuplicate)
            {
                var other = await _tenantRepository.GetByIdentityNumberAsync(number, isNew ? null : tenant.Id);
                if (other != null) return (null, null, other);
            }

            tenant.FullName = input.FullName.Trim();
            tenant.Phone = phone;
            tenant.IdentityCardNumber = number;
            if (isNew) await _tenantRepository.AddAsync(tenant);
            else await _tenantRepository.UpdateAsync(tenant);
            return (tenant, null, null);
        }
    }
}