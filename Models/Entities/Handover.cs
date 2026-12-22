namespace NhaTroManagement.Models.Entities
{
    // Biên bản nhận phòng, trả phòng (4.4.1, kho D5), kèm kiểm kê từng món đồ (2.3.2)
    public class Handover
    {
        public int Id { get; set; }

        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

        public HandoverType Type { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;

        // Chỉ số ghi trên biên bản, lấy từ lần ghi điện nước gần nhất
        public decimal? ElectricityIndex { get; set; }
        public decimal? WaterIndex { get; set; }

        public string? Note { get; set; }
        public List<HandoverItem> Items { get; set; } = new();

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public decimal CompensationTotal => Items.Sum(i => i.Compensation);
    }

    public class HandoverItem
    {
        public int Id { get; set; }

        public int HandoverId { get; set; }
        public Handover? Handover { get; set; }

        public int? AssetId { get; set; }
        public RoomAsset? Asset { get; set; }

        // Chép lại tên và số lượng lúc kiểm, để sửa danh sách đồ về sau không làm đổi biên bản cũ (BR45)
        public string AssetName { get; set; } = string.Empty;
        public int Quantity { get; set; }

        public AssetCondition Condition { get; set; }
        public int AffectedQuantity { get; set; }        // Số cái hỏng hoặc mất
        public bool TenantAtFault { get; set; }          // Trả phòng: do khách, không phải hao mòn
        public decimal Compensation { get; set; }
        public string? Note { get; set; }
    }

    public enum HandoverType
    {
        NhanPhong = 0,
        TraPhong = 1
    }
}
