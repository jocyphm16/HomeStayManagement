using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Services.Interfaces
{
    public interface ITenantService
    {
        Task<List<Tenant>> GetAllAsync();
        Task<Tenant?> GetByIdAsync(int id);
        Task CreateAsync(Tenant tenant);
        Task UpdateAsync(Tenant tenant);
    }
}