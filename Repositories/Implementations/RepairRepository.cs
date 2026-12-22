using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class RepairRepository : IRepairRepository
    {
        private readonly ApplicationDbContext _context;

        public RepairRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        private IQueryable<Repair> WithDetails() => _context.Repairs.Include(r => r.Room).Include(r => r.Asset);

        public async Task<List<Repair>> GetAllAsync() =>
            await WithDetails().OrderByDescending(r => r.ReportedDate).ThenByDescending(r => r.Id).ToListAsync();

        public async Task<List<Repair>> GetByRoomAsync(int roomId) =>
            await WithDetails().Where(r => r.RoomId == roomId)
                .OrderByDescending(r => r.ReportedDate).ThenByDescending(r => r.Id).ToListAsync();

        public async Task<Repair?> GetByIdAsync(int id) =>
            await WithDetails().FirstOrDefaultAsync(r => r.Id == id);

        public async Task AddAsync(Repair repair)
        {
            _context.Repairs.Add(repair);
            await _context.SaveChangesAsync();
        }

        public async Task SaveAsync() => await _context.SaveChangesAsync();

        public async Task<List<Repair>> GetUnbilledTenantChargesAsync(int roomId, DateTime fromDate, DateTime toDate) =>
            await _context.Repairs
                .Where(r => r.RoomId == roomId
                            && r.Status == RepairStatus.HoanThanh
                            && r.Payer == RepairPayer.Khach
                            && r.ActualCost > 0
                            && r.CompletedDate >= fromDate.Date
                            && r.CompletedDate < toDate.Date
                            && !_context.InvoiceDetails.Any(d => d.RepairId == r.Id && d.Invoice!.Status != InvoiceStatus.Cancelled))
                .OrderBy(r => r.CompletedDate)
                .ToListAsync();

        public async Task<bool> IsBilledAsync(int repairId) =>
            await _context.InvoiceDetails.AnyAsync(d => d.RepairId == repairId && d.Invoice!.Status != InvoiceStatus.Cancelled);
    }
}
