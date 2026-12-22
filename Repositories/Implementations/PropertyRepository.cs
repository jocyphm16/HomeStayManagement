using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly ApplicationDbContext _context;

        public PropertyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Luôn có ít nhất một cơ sở nhờ DatabaseSeeder
        public async Task<Property> GetCurrentAsync() =>
            await _context.Properties.OrderBy(p => p.Id).FirstAsync();

        public async Task UpdateAsync(Property property)
        {
            property.UpdatedAt = DateTime.Now;
            _context.Properties.Update(property);
            await _context.SaveChangesAsync();
        }
    }
}
