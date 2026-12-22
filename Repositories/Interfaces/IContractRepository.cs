using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IContractRepository
    {
        Task<List<Contract>> GetAllAsync();
        Task<Contract?> GetByIdAsync(int id);
        Task<Contract?> GetActiveByRoomIdAsync(int roomId);
        Task AddAsync(Contract contract);
        Task UpdateAsync(Contract contract);

        Task<ContractOccupant?> GetOccupantAsync(int id);
        Task<bool> HasSignedAsync(int tenantId);

        Task<HeldMoneyEntry?> GetHeldMoneyAsync(int id);
        Task<bool> TransactionCodeExistsAsync(string code);
    }
}
