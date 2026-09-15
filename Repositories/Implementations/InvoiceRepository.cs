using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly ApplicationDbContext _context;

        public InvoiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🆕 Bỏ qua hóa đơn đã Cancelled khi tìm "hóa đơn gần nhất" —
        // tránh tính nhầm nợ kỳ trước (BR-07) từ 1 hóa đơn không còn giá trị
        public async Task<Invoice?> GetLatestByContractIdAsync(int contractId)
        {
            return await _context.Invoices
                .Where(i => i.ContractId == contractId && i.Status != InvoiceStatus.Cancelled)
                .OrderByDescending(i => i.Period)
                .FirstOrDefaultAsync();
        }

        // 🆕 Chỉ trả về hóa đơn CHƯA hủy của kỳ đó — nếu kỳ này đã bị hủy,
        // coi như "chưa có hóa đơn", cho phép tạo lại (nhờ filtered unique index ở DbContext)
        public async Task<Invoice?> GetByContractAndPeriodAsync(int contractId, string period)
        {
            return await _context.Invoices
                .Include(i => i.Details)
                .FirstOrDefaultAsync(i => i.ContractId == contractId
                                        && i.Period == period
                                        && i.Status != InvoiceStatus.Cancelled);
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            return await _context.Invoices
                .Include(i => i.Details)
                .Include(i => i.Contract).ThenInclude(c => c!.Room)
                .Include(i => i.Contract).ThenInclude(c => c!.Tenant)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<List<Invoice>> GetAllAsync()
        {
            return await _context.Invoices
                .Include(i => i.Contract).ThenInclude(c => c!.Room)
                .Include(i => i.Contract).ThenInclude(c => c!.Tenant)
                .OrderByDescending(i => i.Period)
                .ToListAsync();
        }

        // 🆕 Loại Cancelled ra khỏi danh sách công nợ
        public async Task<List<Invoice>> GetUnpaidByContractIdAsync(int contractId)
        {
            return await _context.Invoices
                .Where(i => i.ContractId == contractId
                            && i.Status != InvoiceStatus.DaThuDu
                            && i.Status != InvoiceStatus.Cancelled)
                .ToListAsync();
        }

        public async Task<List<Invoice>> GetAllUnpaidAsync()
        {
            return await _context.Invoices
                .Include(i => i.Contract).ThenInclude(c => c!.Room)
                .Include(i => i.Contract).ThenInclude(c => c!.Tenant)
                .Where(i => i.Status != InvoiceStatus.DaThuDu
                            && i.Status != InvoiceStatus.Cancelled)
                .OrderBy(i => i.Period)
                .ToListAsync();
        }

        public async Task AddAsync(Invoice invoice)
        {
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Invoice invoice)
        {
            _context.Invoices.Update(invoice);
            await _context.SaveChangesAsync();
        }
    }
}