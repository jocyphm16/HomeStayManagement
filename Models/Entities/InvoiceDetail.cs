namespace NhaTroManagement.Models.Entities
{
    public class InvoiceDetail
    {
        public int Id { get; set; }

        public int InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }

        public InvoiceItemType ItemType { get; set; }
        public decimal? OldValue { get; set; }
        public decimal? NewValue { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }

        public string? Note { get; set; } // 🆕 Ghi chú cho Other/Discount (VD: "Sửa vòi nước")

        // Dòng sửa chữa khách chịu: lần sửa được tính vào hóa đơn này
        public int? RepairId { get; set; }
        public Repair? Repair { get; set; }
    }
}