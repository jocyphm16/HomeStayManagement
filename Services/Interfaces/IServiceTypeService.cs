using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;

namespace NhaTroManagement.Services.Interfaces
{
    // Danh mục dịch vụ (5.1.1), đơn giá (5.1.2), đăng ký dịch vụ cho hợp đồng (5.1.3)
    public interface IServiceTypeService
    {
        Task<ServiceCatalogViewModel> GetCatalogAsync();
        Task<ServiceDetailsViewModel?> GetDetailsAsync(int id);
        Task<List<ServiceType>> GetActiveAsync();
        Task<(int? Id, string? Error)> SaveAsync(ServiceTypeInput input);
        Task<(bool Success, string? Error)> AddPriceAsync(int id, ServicePriceInput input);
        Task<(bool Success, string? Error, int? ServiceTypeId)> DeletePriceAsync(int priceId);
        Task<(bool Success, string? Error)> SetActiveAsync(int id, bool active);
        Task<(bool Success, string? Error)> DeleteAsync(int id);

        Task<(bool Success, string? Error)> RegisterAsync(RegistrationInput input);
        Task<(bool Success, string? Error, int? ContractId)> EndRegistrationAsync(int registrationId, DateTime? endDate);
    }
}
