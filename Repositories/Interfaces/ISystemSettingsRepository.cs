using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface ISystemSettingsRepository
    {
        Task<SystemSettings> GetCurrentAsync();
        Task UpdateAsync(SystemSettings settings);
    }
}