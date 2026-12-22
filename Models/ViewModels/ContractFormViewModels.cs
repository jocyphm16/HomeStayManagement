using System.ComponentModel.DataAnnotations;
using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Models.ViewModels
{
    // Gia hạn hợp đồng
    public class ContractRenewViewModel
    {
        public int ContractId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày kết thúc mới")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày kết thúc mới")]
        public DateTime NewEndDate { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Giá thuê phải lớn hơn 0")]
        [Display(Name = "Giá thuê mới (bỏ trống nếu giữ nguyên)")]
        public decimal? NewRentPrice { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Giá mới có hiệu lực từ")]
        public DateTime? RentEffectiveDate { get; set; }

        [StringLength(300, ErrorMessage = "Ghi chú dài quá 300 ký tự")]
        [Display(Name = "Ghi chú")]
        public string? Note { get; set; }

        public Contract? Contract { get; set; }
    }

    // Đổi giá thuê hoặc mức cọc khi chưa tới lúc gia hạn
    public class ContractTermsViewModel
    {
        public int ContractId { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Giá thuê phải lớn hơn 0")]
        [Display(Name = "Giá thuê mỗi tháng")]
        public decimal? NewRentPrice { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Giá mới có hiệu lực từ")]
        public DateTime? RentEffectiveDate { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Mức cọc không hợp lệ")]
        [Display(Name = "Mức cọc")]
        public decimal? NewDepositAmount { get; set; }

        [Required(ErrorMessage = "Ghi lý do hoặc nội dung hai bên thỏa thuận")]
        [StringLength(300, ErrorMessage = "Nội dung dài quá 300 ký tự")]
        [Display(Name = "Nội dung thỏa thuận")]
        public string? Note { get; set; }

        public Contract? Contract { get; set; }
    }

    // Khách nộp tiền cọc, tạm ứng
    public class HeldMoneyInput
    {
        public int ContractId { get; set; }

        [Display(Name = "Tiền cọc")]
        public decimal Deposit { get; set; }

        [Display(Name = "Tạm ứng")]
        public decimal Advance { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày nhận")]
        public DateTime Date { get; set; } = DateTime.Today;

        [Display(Name = "Hình thức")]
        public PaymentMethod Method { get; set; }

        [StringLength(50, ErrorMessage = "Mã giao dịch dài quá 50 ký tự")]
        [Display(Name = "Mã giao dịch ngân hàng")]
        public string? TransactionCode { get; set; }

        [StringLength(200, ErrorMessage = "Ghi chú dài quá 200 ký tự")]
        [Display(Name = "Ghi chú")]
        public string? Note { get; set; }
    }

    public class OccupantAddViewModel
    {
        public int ContractId { get; set; }

        [Display(Name = "Người đã có hồ sơ")]
        public int? TenantId { get; set; }

        [StringLength(100, ErrorMessage = "Họ tên dài quá 100 ký tự")]
        [Display(Name = "Họ và tên")]
        public string? FullName { get; set; }

        [RegularExpression(TenantViewModel.PhonePattern, ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại (nếu có)")]
        public string? Phone { get; set; }

        [RegularExpression(TenantViewModel.IdentityPattern, ErrorMessage = "Số CCCD gồm 12 chữ số (CMND cũ 9 chữ số)")]
        [Display(Name = "Số CCCD (nếu có)")]
        public string? IdentityCardNumber { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập ngày đến")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày đến")]
        public DateTime MoveInDate { get; set; } = DateTime.Today;

        public Contract? Contract { get; set; }
        public List<Tenant> Tenants { get; set; } = new();
    }

    public class OccupantDatesViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập ngày đến")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày đến")]
        public DateTime MoveInDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày đi (bỏ trống nếu còn ở)")]
        public DateTime? MoveOutDate { get; set; }

        public ContractOccupant? Occupant { get; set; }
    }
}
