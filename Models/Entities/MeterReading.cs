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

        public DateTime RecordedAt { get; set; } = DateTime.Now;
    }
}