namespace NhaTroManagement.Models.Entities
{
    public class Contract
    {
        public int Id { get; set; }

        public int RoomId { get; set; }
        public Room? Room { get; set; }

        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ActualEndDate { get; set; }

        public decimal RentPrice { get; set; }
        public decimal DepositAmount { get; set; }
        public decimal AdvanceBalance { get; set; }

        public ContractStatus Status { get; set; } = ContractStatus.Active;

        // 🆕 Theo dõi quyết định gia hạn của chủ nhà khi hợp đồng gần hết hạn
        public ContractRenewalStatus RenewalStatus { get; set; } = ContractRenewalStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}