using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
        }

        public async Task<Payment?> GetByIdAsync(int id) =>
            await _context.Payments.FirstOrDefaultAsync(p => p.Id == id);

        public async Task<List<Payment>> GetByInvoiceIdAsync(int invoiceId)
        {
            return await _context.Payments
                .Where(p => p.InvoiceId == invoiceId)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<List<Payment>> GetBetweenAsync(DateTime from, DateTime to) =>
            await _context.Payments
                .Include(p => p.Invoice).ThenInclude(i => i!.Contract).ThenInclude(c => c!.Room)
                .Include(p => p.Invoice).ThenInclude(i => i!.Contract).ThenInclude(c => c!.Tenant)
                .Where(p => p.PaymentDate >= from && p.PaymentDate < to)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

        public async Task SaveAsync() => await _context.SaveChangesAsync();

        public async Task<bool> TransactionCodeExistsAsync(string code) =>
            await _context.Payments.AnyAsync(p => p.TransactionCode == code && p.CancelledAt == null)
            || await _context.HeldMoneyEntries.AnyAsync(e => e.TransactionCode == code && e.CancelledAt == null);
    }
}
