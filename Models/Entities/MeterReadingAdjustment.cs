namespace NhaTroManagement.Models.Entities
{
    // Lần sửa chỉ số ghi sai (5.2.2): giữ số trước khi sửa và lý do (BR35)
    public class MeterReadingAdjustment
    {
        public int Id { get; set; }

        public int MeterReadingId { get; set; }
        public MeterReading? MeterReading { get; set; }

        public decimal OldElectricityOld { get; set; }
        public decimal OldElectricityNew { get; set; }
        public decimal OldWaterOld { get; set; }
        public decimal OldWaterNew { get; set; }

        public string Reason { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
