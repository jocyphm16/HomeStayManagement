using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;

namespace NhaTroManagement.Services.Interfaces
{
    public interface IContractService
    {
        Task<List<Contract>> GetAllAsync();
        Task<Contract?> GetByIdAsync(int id);
        Task<ContractDetailsViewModel?> GetDetailsAsync(int id);

        Task<(int? ContractId, string? Error)> CreateAsync(ContractCreateViewModel input);
        Task<(bool Success, string? Error)> RenewAsync(ContractRenewViewModel input);
        Task<(bool Success, string? Error)> ChangeTermsAsync(ContractTermsViewModel input);
        Task<(bool Success, string? Error)> ConfirmNotRenewingAsync(int contractId);
        Task<(bool Success, string? Error, decimal? RefundAmount)> TerminateAsync(int contractId);
    }
}
