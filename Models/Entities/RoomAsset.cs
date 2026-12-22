namespace NhaTroManagement.Models.Entities
{
    // Đồ đạc, thiết bị trong phòng (2.3.1, kho D3). Bỏ đi hoặc thanh lý thì ghi ngày, không xóa
    // để biên bản và lịch sử sửa chữa cũ vẫn đọc được.
    public class RoomAsset
    {
        public int Id { get; set; }

        public int RoomId { get; set; }
        public Room? Room { get; set; }

        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        public AssetCondition Condition { get; set; } = AssetCondition.Tot;

        // Tiền khách đền cho mỗi cái nếu làm hỏng hoặc mất (BR26)
        public decimal CompensationValue { get; set; }
        public string? Note { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Today;
        public DateTime? RemovedDate { get; set; }
        public string? RemovedReason { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsInUse => RemovedDate == null;
    }

    public enum AssetCondition
    {
        Tot = 0,
        Hong = 1,
        Mat = 2
    }
}
