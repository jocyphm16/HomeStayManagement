namespace NhaTroManagement.Models.Entities
{
    // Lịch sử gia hạn và đổi điều khoản của hợp đồng (BR22). Ô nào không đổi thì để trống.
    public class ContractChange
    {
        public int Id { get; set; }

        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

        public ContractChangeType Type { get; set; }

        public DateTime? OldEndDate { get; set; }
        public DateTime? NewEndDate { get; set; }

        public decimal? OldRentPrice { get; set; }
        public decimal? NewRentPrice { get; set; }
        public DateTime? RentEffectiveDate { get; set; }

        public decimal? OldDepositAmount { get; set; }
        public decimal? NewDepositAmount { get; set; }

        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public enum ContractChangeType
    {
        GiaHan = 0,
        DoiDieuKhoan = 1
    }
}
