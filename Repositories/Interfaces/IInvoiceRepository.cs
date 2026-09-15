using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<Invoice?> GetLatestByContractIdAsync(int contractId);
        Task<Invoice?> GetByContractAndPeriodAsync(int contractId, string period);
        Task<Invoice?> GetByIdAsync(int id);
        Task<List<Invoice>> GetAllAsync();
        Task<List<Invoice>> GetUnpaidByContractIdAsync(int contractId);
        Task<List<Invoice>> GetAllUnpaidAsync();
        Task AddAsync(Invoice invoice);
        Task UpdateAsync(Invoice invoice);
    }
}