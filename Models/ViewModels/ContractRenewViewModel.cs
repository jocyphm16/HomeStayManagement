using System.ComponentModel.DataAnnotations;

namespace NhaTroManagement.Models.ViewModels
{
    public class ContractRenewViewModel
    {
        public int ContractId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày kết thúc mới")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày kết thúc mới")]
        public DateTime NewEndDate { get; set; }

        [Display(Name = "Giá thuê mới (bỏ trống nếu giữ nguyên)")]
        public decimal? NewRentPrice { get; set; }
    }
}