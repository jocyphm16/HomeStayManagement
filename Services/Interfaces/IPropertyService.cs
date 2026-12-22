using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Services.Interfaces
{
    public interface IPropertyService
    {
        Task<Property> GetCurrentAsync();
        Task<(bool Success, string? Error)> UpdateAsync(Property property);
    }
}
