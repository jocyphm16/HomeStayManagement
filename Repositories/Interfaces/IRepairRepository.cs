using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IRepairRepository
    {
        Task<List<Repair>> GetAllAsync();
        Task<List<Repair>> GetByRoomAsync(int roomId);
        Task<Repair?> GetByIdAsync(int id);
        Task AddAsync(Repair repair);
        Task SaveAsync();

        // Sửa chữa khách chịu, làm xong trong khoảng [fromDate, toDate), chưa nằm trong hóa đơn nào còn hiệu lực
        Task<List<Repair>> GetUnbilledTenantChargesAsync(int roomId, DateTime fromDate, DateTime toDate);
        Task<bool> IsBilledAsync(int repairId);
    }
}
