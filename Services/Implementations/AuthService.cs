using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class AuthService : IAuthService
    {
        // Đề xuất, chưa có quy định của chủ nhà trọ: sai 5 lần thì chờ 15 phút
        private const int MaxFailedLogins = 5;
        private static readonly TimeSpan LockTime = TimeSpan.FromMinutes(15);

        // Bỏ các ký tự dễ đọc nhầm khi chép tay: 0 và O, 1 và I
        private const string CodeAlphabet = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";

        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher<User> _hasher = new();

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> GetByIdAsync(int id) => await _userRepository.GetByIdAsync(id);

        public async Task<(User? User, string? Error)> LoginAsync(string username, string password)
        {
            const string wrong = "Sai tài khoản hoặc mật khẩu";

            var user = await _userRepository.GetByUsernameAsync(username);
            if (user == null) return (null, wrong);

            if (user.LockedUntil > DateTime.Now)
            {
                var minutes = (int)Math.Ceiling((user.LockedUntil.Value - DateTime.Now).TotalMinutes);
                return (null, $"Nhập sai nhiều lần nên tạm khóa đăng nhập. Thử lại sau {minutes} phút, hoặc dùng mã khôi phục.");
            }

            if (!Matches(user, user.PasswordHash, password))
            {
                if (await _userRepository.AddFailedLoginAsync(user.Id) >= MaxFailedLogins)
                {
                    user.FailedLoginCount = 0;
                    user.LockedUntil = DateTime.Now.Add(LockTime);
                    await _userRepository.UpdateAsync(user);
                }
                return (null, wrong);
            }

            Unlock(user);
            await _userRepository.UpdateAsync(user);
            return (user, null);
        }

        public async Task<(bool Success, string? Error)> UpdateProfileAsync(int userId, string username, string fullName)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return (false, "Tài khoản không tồn tại");

            username = username.Trim();
            var other = await _userRepository.GetByUsernameAsync(username);
            if (other != null && other.Id != userId) return (false, "Tên đăng nhập này đã có người dùng");

            user.Username = username;
            user.FullName = fullName.Trim();
            await _userRepository.UpdateAsync(user);
            return (true, null);
        }

        public async Task<(User? User, string? Error, string? RecoveryCode)> ChangePasswordAsync(
            int userId, string currentPassword, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return (null, "Tài khoản không tồn tại", null);
            if (!Matches(user, user.PasswordHash, currentPassword)) return (null, "Mật khẩu hiện tại không đúng", null);
            if (currentPassword == newPassword) return (null, "Mật khẩu mới phải khác mật khẩu hiện tại", null);

            SetPassword(user, newPassword);
            var code = user.RecoveryCodeHash == null ? NewRecoveryCode(user) : null;
            await _userRepository.UpdateAsync(user);
            return (user, null, code);
        }

        public async Task<(User? User, string? Error, string? RecoveryCode)> ResetPasswordAsync(
            string username, string recoveryCode, string newPassword)
        {
            // Mã dài 16 ký tự ngẫu nhiên nên không cần khóa khi nhập sai. Nhờ vậy khi trang đăng nhập
            // đang bị khóa vì có người thử mật khẩu, chủ nhà trọ vẫn vào được bằng mã này.
            var user = await _userRepository.GetByUsernameAsync(username);
            if (user?.RecoveryCodeHash == null || !Matches(user, user.RecoveryCodeHash, PlainCode(recoveryCode)))
                return (null, "Tên đăng nhập hoặc mã khôi phục không đúng", null);

            SetPassword(user, newPassword);
            var code = NewRecoveryCode(user);
            await _userRepository.UpdateAsync(user);
            return (user, null, code);
        }

        public async Task<(string? RecoveryCode, string? Error)> CreateRecoveryCodeAsync(int userId, string currentPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return (null, "Tài khoản không tồn tại");
            if (!Matches(user, user.PasswordHash, currentPassword)) return (null, "Mật khẩu hiện tại không đúng");

            var code = NewRecoveryCode(user);
            await _userRepository.UpdateAsync(user);
            return (code, null);
        }

        private bool Matches(User user, string hash, string value) =>
            _hasher.VerifyHashedPassword(user, hash, value) != PasswordVerificationResult.Failed;

        private void SetPassword(User user, string password)
        {
            user.PasswordHash = _hasher.HashPassword(user, password);
            user.MustChangePassword = false;
            user.SecurityStamp = Guid.NewGuid().ToString("N");
            Unlock(user);
        }

        private static void Unlock(User user)
        {
            user.FailedLoginCount = 0;
            user.LockedUntil = null;
        }

        private string NewRecoveryCode(User user)
        {
            var code = RandomNumberGenerator.GetString(CodeAlphabet, 16);
            user.RecoveryCodeHash = _hasher.HashPassword(user, code);
            return string.Join('-', code.Chunk(4).Select(part => new string(part)));
        }

        private static string PlainCode(string code) =>
            new(code.ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());
    }
}
