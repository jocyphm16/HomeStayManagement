using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface ITenantRepository
    {
        Task<List<Tenant>> GetAllAsync();
        Task<Tenant?> GetByIdAsync(int id);
        Task<Tenant?> GetByIdentityNumberAsync(string number, int? excludeId = null);
        Task AddAsync(Tenant tenant);
        Task UpdateAsync(Tenant tenant);
    }
}