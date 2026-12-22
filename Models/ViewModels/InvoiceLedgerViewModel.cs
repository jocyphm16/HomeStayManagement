using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Models.ViewModels
{
    // Sổ tháng: mỗi phòng một dòng, gồm cả phòng chưa lập hóa đơn
    public class InvoiceLedgerViewModel
    {
        public string Period { get; set; } = string.Empty;
        public List<LedgerPeriod> Periods { get; set; } = new();
        public List<LedgerRow> Rows { get; set; } = new();
        public List<Invoice> Cancelled { get; set; } = new();

        public int InvoiceCount => Rows.Count(r => r.Invoice != null);
        public int ReadyCount => Rows.Count(r => r.Invoice == null && r.HasReading);
        public int MissingCount => Rows.Count(r => r.Invoice == null && !r.HasReading);
        public decimal Billed => Rows.Sum(r => r.Invoice?.TotalAmount ?? 0);
        public decimal Collected => Rows.Sum(r => r.Invoice?.PaidAmount ?? 0);
        public decimal Remaining => Billed - Collected;
        public decimal OldDebt => Rows.Sum(r => r.OldDebt);
    }

    public class LedgerPeriod
    {
        public string Period { get; set; } = string.Empty;
        public bool HasDebt { get; set; }
    }

    public class LedgerRow
    {
        public int ContractId { get; set; }
        public string RoomCode { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;
        public Invoice? Invoice { get; set; }
        public bool HasReading { get; set; }
        public decimal OldDebt { get; set; } // Nợ của các kỳ trước kỳ đang xem

        public InvoiceDetail? Item(InvoiceItemType type) => Invoice?.Details.FirstOrDefault(d => d.ItemType == type);
        public decimal Sum(InvoiceItemType type) => Invoice?.Details.Where(d => d.ItemType == type).Sum(d => d.Amount) ?? 0;

        // Phí khác trừ giảm trừ và phần tạm ứng đã trừ
        public decimal Adjustment => Invoice == null ? 0
            : Invoice.Details.Where(d => d.ItemType == InvoiceItemType.Other).Sum(d => d.Amount)
              - Invoice.Details.Where(d => d.ItemType == InvoiceItemType.Discount).Sum(d => d.Amount)
              - Invoice.AdvanceDeducted;
    }

    public class InvoiceDetailsViewModel
    {
        public Invoice Invoice { get; set; } = new();
        public List<Payment> Payments { get; set; } = new();   // Gồm cả khoản đã hủy
        public List<Invoice> OtherUnpaid { get; set; } = new(); // Hóa đơn khác của khách này còn nợ
        public bool HasBankAccount { get; set; }

        public decimal Remaining => Invoice.TotalAmount - Invoice.PaidAmount;
        public bool CanPay => Invoice.Status is InvoiceStatus.ChuaThu or InvoiceStatus.ThuMotPhan;
        public bool CanCancel => CanPay && Invoice.PaidAmount == 0;
    }

    public class DebtorViewModel
    {
        public Contract Contract { get; set; } = new();
        public List<Invoice> Invoices { get; set; } = new(); // Cũ nhất đứng trước
        public decimal Total => Invoices.Sum(i => i.TotalAmount - i.PaidAmount);
        public int LateDays => Math.Max(0, Invoices.Max(i => (DateTime.Today - i.DueDate.Date).Days));
    }
}
