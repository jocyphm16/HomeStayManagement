namespace NhaTroManagement.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        // Đang dùng mật khẩu ban đầu thì phải đổi trước khi vào phần mềm (BR02)
        public bool MustChangePassword { get; set; }
        // Đổi mật khẩu thì đổi chuỗi này: các máy khác đang đăng nhập phải đăng nhập lại
        public string SecurityStamp { get; set; } = Guid.NewGuid().ToString("N");
        // Mã khôi phục để đặt lại mật khẩu khi quên, chỉ lưu bản băm
        public string? RecoveryCodeHash { get; set; }

        public int FailedLoginCount { get; set; }
        public DateTime? LockedUntil { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}