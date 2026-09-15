using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Services.Interfaces
{
    public interface IAuthService
    {
        Task<User?> ValidateUserAsync(string username, string password);
    }
}