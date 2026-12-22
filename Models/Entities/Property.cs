namespace NhaTroManagement.Models.Entities
{
    // Cơ sở cho thuê. Phòng, đơn giá và tài khoản nhận tiền đều thuộc một cơ sở (BR03).
    // Hiện chỉ dùng một cơ sở, được tạo sẵn trong DatabaseSeeder.
    public class Property
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? OwnerName { get; set; }
        public string? OwnerPhone { get; set; }

        // Đơn giá điện, nước, dịch vụ nằm ở ServiceType, ServicePrice (5.1)

        public string? BankBin { get; set; }              // Mã BIN ngân hàng (VD: 970436 = Vietcombank)
        public string? BankAccountNumber { get; set; }
        public string? BankAccountHolder { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
