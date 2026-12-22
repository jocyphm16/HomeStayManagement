using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;

namespace NhaTroManagement.Services.Interfaces
{
    // Người ở cùng trong hợp đồng
    public interface IOccupantService
    {
        Task<ContractOccupant?> GetByIdAsync(int id);
        Task<(bool Success, string? Error)> AddAsync(OccupantAddViewModel input);
        Task<(bool Success, string? Error)> UpdateDatesAsync(int id, DateTime moveInDate, DateTime? moveOutDate);
    }
}
