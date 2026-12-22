using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Services.Interfaces
{
    public interface IAuthService
    {
        Task<User?> GetByIdAsync(int id);
        Task<(User? User, string? Error)> LoginAsync(string username, string password);
        Task<(bool Success, string? Error)> UpdateProfileAsync(int userId, string username, string fullName);

        // Trả về mã khôi phục mới nếu tài khoản chưa có mã nào
        Task<(User? User, string? Error, string? RecoveryCode)> ChangePasswordAsync(int userId, string currentPassword, string newPassword);

        // Dùng mã khôi phục để đặt lại mật khẩu; mã cũ hết hiệu lực, trả về mã mới
        Task<(User? User, string? Error, string? RecoveryCode)> ResetPasswordAsync(string username, string recoveryCode, string newPassword);

        Task<(string? RecoveryCode, string? Error)> CreateRecoveryCodeAsync(int userId, string currentPassword);
    }
}
