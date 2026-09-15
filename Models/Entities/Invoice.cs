namespace NhaTroManagement.Models.Entities
{
    public class Invoice
    {
        public int Id { get; set; }

        public string InvoiceCode { get; set; } = string.Empty; // 🆕 VD: HD202608-P101-15

        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

        public string Period { get; set; } = string.Empty;

        public decimal PreviousDebtAmount { get; set; }
        public decimal AdvanceDeducted { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }

        public InvoiceStatus Status { get; set; } = InvoiceStatus.ChuaThu;
        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<InvoiceDetail> Details { get; set; } = new();
    }
}