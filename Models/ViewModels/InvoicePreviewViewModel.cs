using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Models.ViewModels
{
    public class InvoiceBatchPreviewViewModel
    {
        public string Period { get; set; } = string.Empty;
        public List<InvoicePreviewRowViewModel> Rows { get; set; } = new();
    }

    public class InvoicePreviewRowViewModel
    {
        public int ContractId { get; set; }
        public string RoomCode { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;

        public decimal RentAmount { get; set; }
        public decimal ElectricityQuantity { get; set; }
        public decimal ElectricityAmount { get; set; }
        public decimal WaterQuantity { get; set; }
        public decimal WaterAmount { get; set; }
        public bool WaterByPerson { get; set; }      // Nước tính theo người (CR-09)
        public string WaterBasis => WaterByPerson ? $"{WaterQuantity:0} người" : $"{WaterQuantity:0.##} số";
        public decimal ServiceAmount { get; set; }
        public List<ServiceLine> ServiceLines { get; set; } = new();
        public decimal ElectricityUnitPrice { get; set; }
        public decimal WaterUnitPrice { get; set; }

        // Sửa chữa khách chịu đã làm xong, chưa tính vào hóa đơn nào
        public List<Repair> RepairCharges { get; set; } = new();
        public decimal RepairAmount => RepairCharges.Sum(r => r.ActualCost ?? 0);

        public decimal GrossAmount { get; set; }
        public decimal AdvanceDeducted { get; set; }
        public decimal PreviousDebtAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public bool AlreadyInvoiced { get; set; }
        public bool MissingMeterReading { get; set; }

        // 🆕 Nhập tay tại màn hình Preview
        public decimal? OtherFeeAmount { get; set; }
        public string? OtherFeeNote { get; set; }
        public decimal? DiscountAmount { get; set; }
        public string? DiscountNote { get; set; }
    }

    // 🆕 Dữ liệu gửi lên khi xác nhận tạo hóa đơn
    public class InvoiceAdjustmentInput
    {
        public int ContractId { get; set; }
        public decimal OtherFeeAmount { get; set; }
        public string? OtherFeeNote { get; set; }
        public decimal DiscountAmount { get; set; }
        public string? DiscountNote { get; set; }
    }
}