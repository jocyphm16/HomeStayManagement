namespace NhaTroManagement.Models.Entities
{
    public class Payment
    {
        public int Id { get; set; }

        public int InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }

        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string? Note { get; set; }

        // Chuyển khoản do chủ nhà trọ tự kiểm tra rồi nhập mã giao dịch (BR49, BR50)
        public PaymentMethod Method { get; set; } = PaymentMethod.TienMat;
        public string? TransactionCode { get; set; }

        // Ghi nhầm thì hủy kèm lý do, không xóa (BR52)
        public DateTime? CancelledAt { get; set; }
        public string? CancelReason { get; set; }
    }
}