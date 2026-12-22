namespace NhaTroManagement.Models.Entities
{
    public class MeterReading
    {
        public int Id { get; set; }

        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

        public string Period { get; set; } = string.Empty; // "2026-08"

        public decimal ElectricityOld { get; set; }
        public decimal ElectricityNew { get; set; }
        public decimal WaterOld { get; set; }
        public decimal WaterNew { get; set; }

        // Ngày chốt chỉ số: đơn giá và số người ở được lấy theo ngày này (BR14, BR31)
        public DateTime RecordedAt { get; set; } = DateTime.Now;

        public List<MeterReadingAdjustment> Adjustments { get; set; } = new();
    }
}