using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class MeterReadingRepository : IMeterReadingRepository
    {
        private readonly ApplicationDbContext _context;

        public MeterReadingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MeterReading?> GetLatestBeforeAsync(int roomId, string period, int contractId)
        {
            return await _context.MeterReadings
                .Where(m => m.Contract!.RoomId == roomId
                            && (string.Compare(m.Period, period) < 0 || (m.Period == period && m.ContractId != contractId)))
                .OrderByDescending(m => m.Period).ThenByDescending(m => m.RecordedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<List<MeterReading>> GetByRoomAsync(int roomId) =>
            await _context.MeterReadings
                .Include(m => m.Contract).ThenInclude(c => c!.Tenant)
                .Include(m => m.Adjustments)
                .Where(m => m.Contract!.RoomId == roomId)
                .OrderByDescending(m => m.Period).ThenByDescending(m => m.RecordedAt)
                .ToListAsync();

        public async Task<MeterReading?> GetByIdAsync(int id) =>
            await _context.MeterReadings
                .Include(m => m.Contract).ThenInclude(c => c!.Room)
                .Include(m => m.Contract).ThenInclude(c => c!.Tenant)
                .Include(m => m.Adjustments)
                .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<bool> HasActiveInvoiceAsync(int contractId, string period) =>
            await _context.Invoices.AnyAsync(i => i.ContractId == contractId && i.Period == period && i.Status != InvoiceStatus.Cancelled);

        public async Task SaveAsync() => await _context.SaveChangesAsync();

        public async Task<MeterReading?> GetByContractAndPeriodAsync(int contractId, string period)
        {
            return await _context.MeterReadings
                .FirstOrDefaultAsync(m => m.ContractId == contractId && m.Period == period);
        }

        // Các hợp đồng đã có chỉ số trong kỳ, lấy một lần thay vì hỏi từng hợp đồng
        public async Task<HashSet<int>> GetContractIdsByPeriodAsync(string period)
        {
            return await _context.MeterReadings
                .Where(m => m.Period == period)
                .Select(m => m.ContractId)
                .ToHashSetAsync();
        }

        public async Task<List<MeterReading>> GetSinceAsync(string fromPeriod)
        {
            return await _context.MeterReadings
                .Include(m => m.Adjustments)
                .Include(m => m.Contract).ThenInclude(c => c!.Room)
                .Include(m => m.Contract).ThenInclude(c => c!.Tenant)
                .Where(m => string.Compare(m.Period, fromPeriod) >= 0)
                .OrderByDescending(m => m.Period)
                .ToListAsync();
        }

        public async Task AddAsync(MeterReading reading)
        {
            _context.MeterReadings.Add(reading);
            await _context.SaveChangesAsync();
        }
    }
}