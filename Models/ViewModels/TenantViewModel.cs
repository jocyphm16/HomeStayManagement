using System.ComponentModel.DataAnnotations;
using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Models.ViewModels
{
    public class TenantViewModel
    {
        public const string PhonePattern = @"^0\d{9,10}$";
        public const string IdentityPattern = @"^(\d{9}|\d{12})$";

        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100, ErrorMessage = "Họ tên dài quá 100 ký tự")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = string.Empty;

        [RegularExpression(PhonePattern, ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string? Phone { get; set; }

        [RegularExpression(IdentityPattern, ErrorMessage = "Số CCCD gồm 12 chữ số (CMND cũ 9 chữ số)")]
        [Display(Name = "Số CCCD")]
        public string? IdentityCardNumber { get; set; }

        // Đã xem cảnh báo trùng số CCCD và vẫn muốn lưu
        public bool AllowDuplicate { get; set; }
        public Tenant? Duplicate { get; set; }
    }
}
