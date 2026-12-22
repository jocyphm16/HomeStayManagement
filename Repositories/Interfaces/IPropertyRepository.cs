using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IPropertyRepository
    {
        Task<Property> GetCurrentAsync();
        Task UpdateAsync(Property property);
    }
}
