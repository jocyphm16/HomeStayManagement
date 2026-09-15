using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class SystemSettingsService : ISystemSettingsService
    {
        private readonly ISystemSettingsRepository _repository;

        public SystemSettingsService(ISystemSettingsRepository repository)
        {
            _repository = repository;
        }

        public async Task<SystemSettings> GetCurrentAsync() => await _repository.GetCurrentAsync();

        public async Task<(bool Success, string? Error)> UpdateAsync(SystemSettings settings)
        {
            if (settings.ElectricityUnitPrice <= 0 || settings.WaterUnitPrice <= 0 || settings.FixedServiceFee < 0)
                return (false, "Đơn giá phải lớn hơn 0");

            await _repository.UpdateAsync(settings);
            return (true, null);
        }
    }
}