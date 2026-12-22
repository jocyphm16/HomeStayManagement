using NhaTroManagement.Data;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task InTransactionAsync(Func<Task> work)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await work();
            await transaction.CommitAsync();
        }
    }
}
