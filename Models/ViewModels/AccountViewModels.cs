using System.ComponentModel.DataAnnotations;

namespace NhaTroManagement.Models.ViewModels
{
    public class ProfileViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100, ErrorMessage = "Họ tên dài quá 100 ký tự")]
        [Display(Name = "Họ tên")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [RegularExpression(@"^[A-Za-z0-9._@-]{3,50}$", ErrorMessage = "Tên đăng nhập dài 3 đến 50 ký tự, chỉ gồm chữ không dấu, số và . _ @ -")]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; } = string.Empty;

        public bool HasRecoveryCode { get; set; }
    }

    public abstract class NewPasswordViewModel : IValidatableObject
    {
        public const int MinLength = 8;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới")]
        [StringLength(100, MinimumLength = MinLength, ErrorMessage = "Mật khẩu mới dài ít nhất {2} ký tự")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu mới")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu mới")]
        [Compare(nameof(NewPassword), ErrorMessage = "Hai lần nhập mật khẩu mới không giống nhau")]
        [DataType(DataType.Password)]
        [Display(Name = "Nhập lại mật khẩu mới")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            // Mật khẩu này nằm trong mã nguồn nên ai cũng có thể biết
            if (NewPassword == "Admin@123")
                yield return new ValidationResult("Không dùng lại mật khẩu có sẵn", new[] { nameof(NewPassword) });
        }
    }

    public class ChangePasswordViewModel : NewPasswordViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu hiện tại")]
        public string CurrentPassword { get; set; } = string.Empty;
    }

    public class ForgotPasswordViewModel : NewPasswordViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mã khôi phục")]
        [Display(Name = "Mã khôi phục")]
        public string RecoveryCode { get; set; } = string.Empty;
    }
}
