using System.ComponentModel.DataAnnotations;

namespace NhaTroManagement.Models.ViewModels
{
    public class PropertyViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên cơ sở")]
        [StringLength(100, ErrorMessage = "Tên cơ sở dài quá 100 ký tự")]
        [Display(Name = "Tên cơ sở")]
        public string Name { get; set; } = string.Empty;


        [Display(Name = "Tên chủ trọ")]
        public string? OwnerName { get; set; }

        [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string? OwnerPhone { get; set; }

        [Display(Name = "Địa chỉ cơ sở")]
        public string? Address { get; set; }

        [Display(Name = "Ngân hàng")]
        public string? BankBin { get; set; }

        [RegularExpression(@"^[0-9A-Za-z]{4,19}$", ErrorMessage = "Số tài khoản chỉ gồm chữ và số, không có khoảng trắng")]
        [Display(Name = "Số tài khoản")]
        public string? BankAccountNumber { get; set; }

        [Display(Name = "Tên chủ tài khoản")]
        public string? BankAccountHolder { get; set; }
    }
}