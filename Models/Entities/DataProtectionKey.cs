namespace NhaTroManagement.Models.Entities
{
    // Khóa dùng để ký cookie đăng nhập và mã chống giả mạo form.
    // Lưu trong database vì máy chủ miễn phí mất hết file mỗi lần khởi động lại.
    public class DataProtectionKey
    {
        public int Id { get; set; }
        public string? FriendlyName { get; set; }
        public string Xml { get; set; } = string.Empty;
    }
}
