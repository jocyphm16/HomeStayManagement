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
    }
}