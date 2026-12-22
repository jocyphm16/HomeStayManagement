namespace NhaTroManagement.Models.Entities
{
    // Sổ tiền giữ hộ khách: tiền cọc và tạm ứng. Đây chưa phải doanh thu (BR54, đề xuất).
    // Số dương là nhận thêm, số âm là trừ đi. Số đang giữ là tổng các dòng chưa hủy.
    public class HeldMoneyEntry
    {
        public int Id { get; set; }

        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

        public HeldMoneyFund Fund { get; set; }
        public HeldMoneyKind Kind { get; set; }
        public decimal Amount { get; set; }

        public DateTime Date { get; set; } = DateTime.Today;
        public PaymentMethod? Method { get; set; }
        public string? TransactionCode { get; set; }
        public string? Note { get; set; }

        // Hóa đơn được trừ bằng tạm ứng
        public int? InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Ghi nhầm thì hủy kèm lý do, không xóa (BR60)
        public DateTime? CancelledAt { get; set; }
        public string? CancelReason { get; set; }
    }

    public enum HeldMoneyFund
    {
        Coc = 0,
        TamUng = 1
    }

    public enum HeldMoneyKind
    {
        Thu = 0,            // Khách nộp
        TruVaoHoaDon = 1,   // Tạm ứng trừ vào tiền phòng
        TraPhong = 2,       // Tất toán khi trả phòng
        DieuChinh = 3       // Chuyển từ dữ liệu cũ
    }

    public enum PaymentMethod
    {
        TienMat = 0,
        ChuyenKhoan = 1,
        ChuaRo = 2          // Khoản ghi trước khi phần mềm lưu hình thức thu
    }
}
