using System.ComponentModel.DataAnnotations;

namespace NhaTroManagement.Models.ViewModels
{
    public class ContractCreateViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn phòng")]
        [Display(Name = "Phòng")]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn khách thuê")]
        [Display(Name = "Khách thuê")]
        public int TenantId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập ngày bắt đầu")]
        [Display(Name = "Ngày bắt đầu")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Display(Name = "Hết hạn (bỏ trống nếu không thời hạn)")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá thuê")]
        [Range(1, double.MaxValue, ErrorMessage = "Giá thuê phải lớn hơn 0")]
        [Display(Name = "Giá thuê mỗi tháng")]
        public decimal RentPrice { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Tiền cọc không hợp lệ")]
        [Display(Name = "Tiền cọc")]
        public decimal DepositAmount { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Tạm ứng không hợp lệ")]
        [Display(Name = "Tạm ứng")]
        public decimal AdvanceAmount { get; set; }
    }
}