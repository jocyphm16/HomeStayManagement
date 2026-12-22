using System.ComponentModel.DataAnnotations;
using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Models.ViewModels
{
    public class RoomViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã phòng")]
        [StringLength(20, ErrorMessage = "Mã phòng dài quá 20 ký tự")]
        [Display(Name = "Mã phòng")]
        public string RoomCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập diện tích")]
        [Range(1, 1000, ErrorMessage = "Diện tích không hợp lệ")]
        [Display(Name = "Diện tích (m²)")]
        public decimal Area { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá thuê")]
        [Range(1, double.MaxValue, ErrorMessage = "Giá thuê phải lớn hơn 0")]
        [Display(Name = "Giá thuê niêm yết")]
        public decimal BaseRent { get; set; }

        // Bỏ trống khi phòng đang có khách hoặc đã ngừng sử dụng
        [Display(Name = "Trạng thái")]
        public RoomStatus? Status { get; set; }
        public bool CanChangeStatus { get; set; }
    }
}