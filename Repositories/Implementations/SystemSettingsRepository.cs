using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class SystemSettingsRepository : ISystemSettingsRepository
    {
        private readonly ApplicationDbContext _context;

        public SystemSettingsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SystemSettings> GetCurrentAsync()
        {
            // Luôn có đúng 1 dòng nhờ seed ở Program.cs
            return await _context.SystemSettings.FirstAsync();
        }

        public async Task UpdateAsync(SystemSettings settings)
        {
            settings.UpdatedAt = DateTime.Now;
            _context.SystemSettings.Update(settings);
            await _context.SaveChangesAsync();
        }
    }
}