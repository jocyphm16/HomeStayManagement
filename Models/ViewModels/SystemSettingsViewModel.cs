using System.ComponentModel.DataAnnotations;

namespace NhaTroManagement.Models.ViewModels
{
    public class SystemSettingsViewModel
    {
        public int Id { get; set; }

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Đơn giá điện phải lớn hơn 0")]
        [Display(Name = "Đơn giá điện (đ/số)")]
        public decimal ElectricityUnitPrice { get; set; }

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Đơn giá nước phải lớn hơn 0")]
        [Display(Name = "Đơn giá nước (đ/số)")]
        public decimal WaterUnitPrice { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Phí dịch vụ không hợp lệ")]
        [Display(Name = "Phí dịch vụ cố định (đ/phòng/tháng)")]
        public decimal FixedServiceFee { get; set; }

        [Display(Name = "Tên chủ trọ")]
        public string? OwnerName { get; set; }

        [Display(Name = "Số điện thoại")]
        public string? OwnerPhone { get; set; }

        [Display(Name = "Địa chỉ")]
        public string? OwnerAddress { get; set; }

        [Display(Name = "Ngân hàng")]
        public string? BankBin { get; set; }

        [Display(Name = "Số tài khoản")]
        public string? BankAccountNumber { get; set; }

        [Display(Name = "Tên chủ tài khoản")]
        public string? BankAccountHolder { get; set; }
    }
}