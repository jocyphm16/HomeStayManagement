using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Data;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(int id) =>
            await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

        public async Task<User?> GetByUsernameAsync(string username)
        {
            // PostgreSQL phân biệt hoa thường: so sánh theo chữ thường để "Admin" và "admin" là một
            var normalized = username.Trim().ToLower();
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == normalized && u.IsActive);
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<int> AddFailedLoginAsync(int userId)
        {
            await _context.Users
                .Where(u => u.Id == userId)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.FailedLoginCount, u => u.FailedLoginCount + 1));
            return await _context.Users.Where(u => u.Id == userId).Select(u => u.FailedLoginCount).FirstAsync();
        }
    }
}
