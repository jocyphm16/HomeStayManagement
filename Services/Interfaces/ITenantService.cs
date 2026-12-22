using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Services.Interfaces
{
    public interface ITenantService
    {
        Task<List<Tenant>> GetAllAsync();
        Task<List<TenantListItem>> GetListAsync();
        Task<TenantDetailsViewModel?> GetDetailsAsync(int id);
        Task<Tenant?> GetByIdAsync(int id);
        // Trùng số CCCD thì trả về hồ sơ đã có để chủ nhà trọ quyết định (BR16)
        Task<(Tenant? Saved, string? Error, Tenant? Duplicate)> SaveAsync(TenantViewModel input);
    }
}