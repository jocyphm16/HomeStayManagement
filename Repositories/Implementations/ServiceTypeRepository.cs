using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class ServiceTypeRepository : IServiceTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public ServiceTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ServiceType>> GetAllAsync(int propertyId) =>
            await _context.ServiceTypes.Include(s => s.Prices)
                .Where(s => s.PropertyId == propertyId)
                .OrderBy(s => s.SortOrder).ThenBy(s => s.Name).ToListAsync();

        public async Task<ServiceType?> GetByIdAsync(int id) =>
            await _context.ServiceTypes.Include(s => s.Prices).FirstOrDefaultAsync(s => s.Id == id);

        public async Task<ServiceType?> GetMeteredAsync(int propertyId, MeterKind meter) =>
            await _context.ServiceTypes.Include(s => s.Prices)
                .FirstOrDefaultAsync(s => s.PropertyId == propertyId && s.Meter == meter);

        public async Task<List<ServiceRegistration>> GetRegistrationsAsync(int serviceTypeId) =>
            await _context.ServiceRegistrations
                .Include(r => r.Contract).ThenInclude(c => c!.Room)
                .Include(r => r.Contract).ThenInclude(c => c!.Tenant)
                .Where(r => r.ServiceTypeId == serviceTypeId)
                .OrderBy(r => r.Contract!.Room!.RoomCode).ThenByDescending(r => r.StartDate)
                .ToListAsync();

        public async Task<bool> NameExistsAsync(int propertyId, string name, int exceptId)
        {
            var normalized = name.Trim().ToLower();
            return await _context.ServiceTypes.AnyAsync(s => s.PropertyId == propertyId && s.Id != exceptId && s.Name.ToLower() == normalized);
        }

        public async Task AddAsync(ServiceType type)
        {
            _context.ServiceTypes.Add(type);
            await _context.SaveChangesAsync();
        }

        public async Task SaveAsync() => await _context.SaveChangesAsync();

        public async Task DeleteAsync(ServiceType type)
        {
            _context.ServicePrices.RemoveRange(type.Prices);
            _context.ServiceTypes.Remove(type);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePriceAsync(ServicePrice price)
        {
            _context.ServicePrices.Remove(price);
            await _context.SaveChangesAsync();
        }
    }
}
