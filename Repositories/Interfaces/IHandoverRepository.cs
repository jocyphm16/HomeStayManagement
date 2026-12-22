using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IHandoverRepository
    {
        Task<Handover?> GetAsync(int contractId, HandoverType type);
        Task AddAsync(Handover handover);
        Task SaveAsync();

        // Lần ghi điện nước gần nhất của phòng, của bất kỳ hợp đồng nào
        Task<MeterReading?> GetLatestReadingAsync(int roomId, int? contractId = null);
        Task<MeterReading?> GetFirstReadingAsync(int contractId);
    }
}
