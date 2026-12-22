namespace NhaTroManagement.Models.Entities
{
    // Một lần sửa chữa hoặc lắp thêm đồ (8.1, kho D9)
    public class Repair
    {
        public int Id { get; set; }

        public int RoomId { get; set; }
        public Room? Room { get; set; }

        // Món đồ được sửa; lắp thêm đồ mới thì nối với món vừa tạo khi làm xong
        public int? AssetId { get; set; }
        public RoomAsset? Asset { get; set; }

        public RepairKind Kind { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public RepairSource Source { get; set; }
        public DateTime ReportedDate { get; set; } = DateTime.Today;
        public RepairStatus Status { get; set; }

        // Giao việc cho thợ (8.1.2)
        public string? WorkerName { get; set; }
        public string? WorkerPhone { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public decimal? EstimatedCost { get; set; }

        // Kết quả (8.1.3). Khách chịu thì được cộng vào hóa đơn kế tiếp của phòng (BR58)
        public DateTime? CompletedDate { get; set; }
        public decimal? ActualCost { get; set; }
        public RepairPayer? Payer { get; set; }
        public string? Result { get; set; }

        // Lắp thêm đồ mới
        public string? NewAssetName { get; set; }
        public int? NewAssetQuantity { get; set; }
        public decimal? NewAssetValue { get; set; }

        public string? CancelReason { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public bool IsOpen => Status is RepairStatus.MoiGhi or RepairStatus.DangLam;
    }

    public enum RepairKind
    {
        SuaChua = 0,
        LapThem = 1
    }

    public enum RepairSource
    {
        KhachBao = 0,
        TuPhatHien = 1
    }

    public enum RepairStatus
    {
        MoiGhi = 0,
        DangLam = 1,
        HoanThanh = 2,
        DaHuy = 3
    }

    public enum RepairPayer
    {
        ChuTro = 0,
        Khach = 1
    }
}
