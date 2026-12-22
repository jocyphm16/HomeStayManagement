using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IMeterReadingRepository
    {
        // Chỉ số gắn với phòng (BR32): lần ghi gần nhất của phòng trước kỳ này, của bất kỳ hợp đồng nào.
        // Cùng kỳ mà là hợp đồng trước (khách đổi giữa tháng) thì cũng tính.
        Task<MeterReading?> GetLatestBeforeAsync(int roomId, string period, int contractId);
        Task<List<MeterReading>> GetSinceAsync(string fromPeriod);
        Task<List<MeterReading>> GetByRoomAsync(int roomId);
        Task<MeterReading?> GetByIdAsync(int id);
        Task<MeterReading?> GetByContractAndPeriodAsync(int contractId, string period);
        Task<HashSet<int>> GetContractIdsByPeriodAsync(string period);
        Task<bool> HasActiveInvoiceAsync(int contractId, string period);
        Task AddAsync(MeterReading reading);
        Task SaveAsync();
    }
}
