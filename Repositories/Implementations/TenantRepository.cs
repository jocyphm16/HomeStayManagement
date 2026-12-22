using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class TenantRepository : ITenantRepository
    {
        private readonly ApplicationDbContext _context;

        public TenantRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Tenant>> GetAllAsync()
        {
            return await _context.Tenants.OrderBy(t => t.FullName).ToListAsync();
        }

        public async Task<Tenant?> GetByIdAsync(int id)
        {
            return await _context.Tenants.FindAsync(id);
        }

        public async Task<Tenant?> GetByIdentityNumberAsync(string number, int? excludeId = null)
        {
            var value = number.Trim();
            return await _context.Tenants
                .OrderBy(t => t.Id)
                .FirstOrDefaultAsync(t => t.IdentityCardNumber == value && (excludeId == null || t.Id != excludeId));
        }

        public async Task AddAsync(Tenant tenant)
        {
            _context.Tenants.Add(tenant);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Tenant tenant)
        {
            tenant.UpdatedAt = DateTime.Now;
            _context.Tenants.Update(tenant);
            await _context.SaveChangesAsync();
        }
    }
}