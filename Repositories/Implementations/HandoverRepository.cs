using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class HandoverRepository : IHandoverRepository
    {
        private readonly ApplicationDbContext _context;

        public HandoverRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Handover?> GetAsync(int contractId, HandoverType type) =>
            await _context.Handovers
                .Include(h => h.Items)
                .FirstOrDefaultAsync(h => h.ContractId == contractId && h.Type == type);

        public async Task AddAsync(Handover handover)
        {
            _context.Handovers.Add(handover);
            await _context.SaveChangesAsync();
        }

        public async Task SaveAsync() => await _context.SaveChangesAsync();

        public async Task<MeterReading?> GetLatestReadingAsync(int roomId, int? contractId = null) =>
            await _context.MeterReadings
                .Where(m => contractId == null
                    ? _context.Contracts.Any(c => c.Id == m.ContractId && c.RoomId == roomId)
                    : m.ContractId == contractId)
                .OrderByDescending(m => m.Period)
                .FirstOrDefaultAsync();

        public async Task<MeterReading?> GetFirstReadingAsync(int contractId) =>
            await _context.MeterReadings.Where(m => m.ContractId == contractId)
                .OrderBy(m => m.Period).FirstOrDefaultAsync();
    }
}
