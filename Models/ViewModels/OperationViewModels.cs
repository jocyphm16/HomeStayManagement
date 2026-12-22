using System.ComponentModel.DataAnnotations;
using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Models.ViewModels
{
    // Thêm hoặc sửa một món đồ trong phòng
    public class AssetInput
    {
        public int Id { get; set; }
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên món đồ")]
        [StringLength(100, ErrorMessage = "Tên dài quá 100 ký tự")]
        [Display(Name = "Tên món đồ")]
        public string Name { get; set; } = string.Empty;

        [Range(1, 999, ErrorMessage = "Số lượng từ 1 đến 999")]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Tình trạng")]
        public AssetCondition Condition { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Số tiền không hợp lệ")]
        [Display(Name = "Tiền đền mỗi cái nếu hỏng, mất")]
        public decimal CompensationValue { get; set; }

        [StringLength(200, ErrorMessage = "Ghi chú dài quá 200 ký tự")]
        [Display(Name = "Ghi chú")]
        public string? Note { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Có trong phòng từ ngày")]
        public DateTime AddedDate { get; set; } = DateTime.Today;

        public Room? Room { get; set; }
    }

    // Biên bản nhận phòng, trả phòng
    public class HandoverFormViewModel
    {
        public int ContractId { get; set; }
        public HandoverType Type { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày lập biên bản")]
        public DateTime Date { get; set; } = DateTime.Today;

        [Range(0, double.MaxValue, ErrorMessage = "Chỉ số không hợp lệ")]
        [Display(Name = "Chỉ số điện")]
        public decimal? ElectricityIndex { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Chỉ số không hợp lệ")]
        [Display(Name = "Chỉ số nước")]
        public decimal? WaterIndex { get; set; }

        // Nước tính theo người thì không hỏi chỉ số nước (CR-09)
        public bool WaterMetered { get; set; } = true;

        [StringLength(300, ErrorMessage = "Ghi chú dài quá 300 ký tự")]
        [Display(Name = "Ghi chú chung")]
        public string? Note { get; set; }

        public List<HandoverItemInput> Items { get; set; } = new();

        public Contract? Contract { get; set; }
        public bool Exists { get; set; }
        public bool HasMoveIn { get; set; }
        public decimal Compensation => Items.Sum(i => i.Compensation);
    }

    public class HandoverItemInput
    {
        public int? AssetId { get; set; }
        public string AssetName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal CompensationValue { get; set; }

        public AssetCondition Condition { get; set; }
        public int AffectedQuantity { get; set; }
        public bool TenantAtFault { get; set; }
        public decimal Compensation { get; set; }

        [StringLength(200, ErrorMessage = "Ghi chú dài quá 200 ký tự")]
        public string? Note { get; set; }

        // Tình trạng lúc nhận phòng, để so khi trả phòng
        public AssetCondition? MoveInCondition { get; set; }
        public string? MoveInNote { get; set; }
    }

    // Ghi một lần sửa chữa hoặc lắp thêm đồ (8.1.1), có thể kèm hẹn thợ và kết quả nếu đã làm xong
    public class RepairInput
    {
        [Required(ErrorMessage = "Vui lòng chọn phòng")]
        [Display(Name = "Phòng")]
        public int RoomId { get; set; }

        [Display(Name = "Việc")]
        public RepairKind Kind { get; set; }

        [Display(Name = "Món đồ")]
        public int? AssetId { get; set; }

        [Required(ErrorMessage = "Vui lòng ghi việc cần làm")]
        [StringLength(150, ErrorMessage = "Dài quá 150 ký tự")]
        [Display(Name = "Việc cần làm")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Dài quá 500 ký tự")]
        [Display(Name = "Mô tả thêm")]
        public string? Description { get; set; }

        [Display(Name = "Ai báo")]
        public RepairSource Source { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày báo")]
        public DateTime ReportedDate { get; set; } = DateTime.Today;

        [StringLength(100, ErrorMessage = "Tên dài quá 100 ký tự")]
        [Display(Name = "Tên đồ lắp thêm")]
        public string? NewAssetName { get; set; }

        [Range(1, 999, ErrorMessage = "Số lượng từ 1 đến 999")]
        [Display(Name = "Số lượng")]
        public int? NewAssetQuantity { get; set; } = 1;

        [Range(0, double.MaxValue, ErrorMessage = "Số tiền không hợp lệ")]
        [Display(Name = "Tiền đền mỗi cái nếu hỏng, mất")]
        public decimal? NewAssetValue { get; set; }

        public RepairAssignInput Assign { get; set; } = new();

        // Ghi lại việc đã làm xong: điền luôn kết quả
        public bool AlreadyDone { get; set; }
        public RepairResultInput Result { get; set; } = new();

        public List<Room> Rooms { get; set; } = new();
        public List<RoomAsset> Assets { get; set; } = new();
    }

    // Giao việc cho thợ (8.1.2)
    public class RepairAssignInput
    {
        [StringLength(100, ErrorMessage = "Tên dài quá 100 ký tự")]
        [Display(Name = "Thợ")]
        public string? WorkerName { get; set; }

        [RegularExpression(TenantViewModel.PhonePattern, ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Điện thoại thợ")]
        public string? WorkerPhone { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày hẹn")]
        public DateTime? ScheduledDate { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Số tiền không hợp lệ")]
        [Display(Name = "Chi phí dự kiến")]
        public decimal? EstimatedCost { get; set; }

        public bool IsEmpty => string.IsNullOrWhiteSpace(WorkerName) && string.IsNullOrWhiteSpace(WorkerPhone)
                               && ScheduledDate == null && EstimatedCost == null;
    }

    // Kết quả (8.1.3)
    public class RepairResultInput
    {
        [DataType(DataType.Date)]
        [Display(Name = "Ngày làm xong")]
        public DateTime? CompletedDate { get; set; } = DateTime.Today;

        [Range(0, double.MaxValue, ErrorMessage = "Số tiền không hợp lệ")]
        [Display(Name = "Chi phí thực tế")]
        public decimal? ActualCost { get; set; }

        [Display(Name = "Ai chịu tiền")]
        public RepairPayer? Payer { get; set; }

        [StringLength(500, ErrorMessage = "Dài quá 500 ký tự")]
        [Display(Name = "Đã làm gì")]
        public string? Result { get; set; }
    }

    public class RepairDetailsViewModel
    {
        public Repair Repair { get; set; } = new();
        public bool IsBilled { get; set; }
        public bool RoomHasTenant { get; set; }
        public RepairAssignInput Assign { get; set; } = new();
        public RepairResultInput Result { get; set; } = new();
    }

    // Thu tiền hóa đơn: tiền mặt (6.2.1) hoặc chuyển khoản đã kiểm tra (6.2.3)
    public class PaymentInput
    {
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public string? TransactionCode { get; set; }
        public DateTime? Date { get; set; }
        public string? Note { get; set; }
    }

    // Tra cứu lịch sử thanh toán (6.2.5)
    public class PaymentHistoryViewModel
    {
        public string Period { get; set; } = string.Empty;
        public List<Payment> Payments { get; set; } = new();
        public List<Payment> Valid => Payments.Where(p => p.CancelledAt == null).ToList();
        public decimal Total(PaymentMethod method) => Valid.Where(p => p.Method == method).Sum(p => p.Amount);
    }
}
