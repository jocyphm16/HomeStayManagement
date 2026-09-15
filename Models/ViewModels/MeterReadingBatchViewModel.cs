using System.ComponentModel.DataAnnotations;

namespace NhaTroManagement.Models.ViewModels
{
    public class MeterReadingBatchViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn kỳ")]
        [Display(Name = "Kỳ (VD: 2026-08)")]
        public string Period { get; set; } = DateTime.Today.ToString("yyyy-MM");

        public List<MeterReadingRowViewModel> Rows { get; set; } = new();
    }

    public class MeterReadingRowViewModel
    {
        public int ContractId { get; set; }
        public string RoomCode { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;

        public decimal ElectricityOld { get; set; }

        [Required(ErrorMessage = "Nhập số điện mới")]
        public decimal? ElectricityNew { get; set; }

        public decimal WaterOld { get; set; }

        [Required(ErrorMessage = "Nhập số nước mới")]
        public decimal? WaterNew { get; set; }

        // true = kỳ đầu tiên, cho phép sửa tay số cũ
        public bool IsFirstReading { get; set; }

        // Đánh dấu nếu kỳ này đã có dữ liệu rồi (để hiển thị cảnh báo, không cho nhập lại)
        public bool AlreadyRecorded { get; set; }
    }
}