namespace NhaTroManagement.Models.Entities
{
    public enum InvoiceStatus
    {
        ChuaThu = 0,
        ThuMotPhan = 1,
        DaThuDu = 2,
        Cancelled = 3
    }

    public enum InvoiceItemType
    {
        Rent = 0,
        Electricity = 1,
        Water = 2,
        Service = 3,
        Other = 4,       // 🆕 Phí khác (VD: sửa chữa phát sinh)
        Discount = 5,     // 🆕 Giảm trừ (VD: khuyến mãi)
        Repair = 6        // Sửa chữa khách chịu (BR58)
    }
}