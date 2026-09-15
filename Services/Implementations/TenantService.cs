using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class TenantService : ITenantService
    {
        private readonly ITenantRepository _tenantRepository;

        public TenantService(ITenantRepository tenantRepository)
        {
            _tenantRepository = tenantRepository;
        }

        public async Task<List<Tenant>> GetAllAsync() => await _tenantRepository.GetAllAsync();

        public async Task<Tenant?> GetByIdAsync(int id) => await _tenantRepository.GetByIdAsync(id);

        public async Task CreateAsync(Tenant tenant) => await _tenantRepository.AddAsync(tenant);

        public async Task UpdateAsync(Tenant tenant) => await _tenantRepository.UpdateAsync(tenant);
    }
}