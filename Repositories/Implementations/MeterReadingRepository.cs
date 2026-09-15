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

        public async Task<MeterReading?> GetLatestByContractIdAsync(int contractId)
        {
            return await _context.MeterReadings
                .Where(m => m.ContractId == contractId)
                .OrderByDescending(m => m.Period)
                .FirstOrDefaultAsync();
        }

        public async Task<MeterReading?> GetByContractAndPeriodAsync(int contractId, string period)
        {
            return await _context.MeterReadings
                .FirstOrDefaultAsync(m => m.ContractId == contractId && m.Period == period);
        }

        public async Task AddAsync(MeterReading reading)
        {
            _context.MeterReadings.Add(reading);
            await _context.SaveChangesAsync();
        }
    }
}