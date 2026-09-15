using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Services.Interfaces
{
    public interface ISystemSettingsService
    {
        Task<SystemSettings> GetCurrentAsync();
        Task<(bool Success, string? Error)> UpdateAsync(SystemSettings settings);
    }
}