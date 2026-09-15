using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IMeterReadingRepository
    {
        Task<MeterReading?> GetLatestByContractIdAsync(int contractId);
        Task<MeterReading?> GetByContractAndPeriodAsync(int contractId, string period);
        Task AddAsync(MeterReading reading);
    }
}