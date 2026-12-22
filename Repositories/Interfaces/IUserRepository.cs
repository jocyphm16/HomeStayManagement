using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByUsernameAsync(string username);
        Task UpdateAsync(User user);

        // Cộng thẳng trong cơ sở dữ liệu để nhiều lần thử cùng lúc không bị đếm sót
        Task<int> AddFailedLoginAsync(int userId);
    }
}
