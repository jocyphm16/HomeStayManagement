using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class ContractRepository : IContractRepository
    {
        private readonly ApplicationDbContext _context;

        public ContractRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        private IQueryable<Contract> WithDetails() => _context.Contracts
            .Include(c => c.Room)
            .Include(c => c.Tenant)
            .Include(c => c.Changes)
            .Include(c => c.Occupants).ThenInclude(o => o.Tenant)
            .Include(c => c.HeldMoney)
            .Include(c => c.Handovers).ThenInclude(h => h.Items)
            .Include(c => c.Services).ThenInclude(s => s.ServiceType).ThenInclude(t => t!.Prices)
            .AsSplitQuery();

        public async Task<List<Contract>> GetAllAsync() =>
            await WithDetails().OrderByDescending(c => c.CreatedAt).ToListAsync();

        public async Task<Contract?> GetByIdAsync(int id) =>
            await WithDetails().FirstOrDefaultAsync(c => c.Id == id);

        public async Task<Contract?> GetActiveByRoomIdAsync(int roomId) =>
            await _context.Contracts.FirstOrDefaultAsync(c => c.RoomId == roomId && c.Status == ContractStatus.Active);

        public async Task AddAsync(Contract contract)
        {
            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();
        }

        // Hợp đồng đọc ra từ đây đã được theo dõi, nên chỉ cần lưu; dòng con mới thêm cũng được ghi
        public async Task UpdateAsync(Contract contract)
        {
            if (_context.Entry(contract).State == EntityState.Detached) _context.Contracts.Update(contract);
            await _context.SaveChangesAsync();
        }

        public async Task<ContractOccupant?> GetOccupantAsync(int id) =>
            await _context.ContractOccupants
                .Include(o => o.Tenant)
                .Include(o => o.Contract).ThenInclude(c => c!.Room)
                .FirstOrDefaultAsync(o => o.Id == id);

        public async Task<bool> HasSignedAsync(int tenantId) =>
            await _context.Contracts.AnyAsync(c => c.TenantId == tenantId);

        public async Task<HeldMoneyEntry?> GetHeldMoneyAsync(int id) =>
            await _context.HeldMoneyEntries.FirstOrDefaultAsync(e => e.Id == id);

        // Một mã chỉ ghi một lần, dù cho tiền cọc hay cho hóa đơn (BR50)
        public async Task<bool> TransactionCodeExistsAsync(string code) =>
            await _context.HeldMoneyEntries.AnyAsync(e => e.CancelledAt == null && e.TransactionCode == code)
            || await _context.Payments.AnyAsync(p => p.CancelledAt == null && p.TransactionCode == code);
    }
}
