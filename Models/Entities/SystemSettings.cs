namespace NhaTroManagement.Models.Entities
{
    public class SystemSettings
    {
        public int Id { get; set; }
        public decimal ElectricityUnitPrice { get; set; }
        public decimal WaterUnitPrice { get; set; }
        public decimal FixedServiceFee { get; set; }

        // 🆕 Thông tin người bán (Seller) — in lên hóa đơn
        public string? OwnerName { get; set; }
        public string? OwnerPhone { get; set; }
        public string? OwnerAddress { get; set; }

        // 🆕 Thông tin nhận chuyển khoản — dùng để sinh QR (KHÔNG hard-code trong code)
        public string? BankBin { get; set; }              // Mã BIN ngân hàng (VD: 970436 = Vietcombank)
        public string? BankAccountNumber { get; set; }
        public string? BankAccountHolder { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}