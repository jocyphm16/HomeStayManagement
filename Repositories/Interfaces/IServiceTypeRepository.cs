using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IServiceTypeRepository
    {
        Task<List<ServiceType>> GetAllAsync(int propertyId);
        Task<ServiceType?> GetByIdAsync(int id);
        Task<ServiceType?> GetMeteredAsync(int propertyId, MeterKind meter);
        Task<List<ServiceRegistration>> GetRegistrationsAsync(int serviceTypeId);
        Task<bool> NameExistsAsync(int propertyId, string name, int exceptId);
        Task AddAsync(ServiceType type);
        Task SaveAsync();
        Task DeleteAsync(ServiceType type);
        Task DeletePriceAsync(ServicePrice price);
    }
}
