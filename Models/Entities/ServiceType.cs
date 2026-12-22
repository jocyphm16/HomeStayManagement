namespace NhaTroManagement.Models.Entities
{
    // Dịch vụ của cơ sở và cách tính phí (5.1.1, kho D6). Điện và nước có sẵn; điện theo đồng hồ, nước theo đồng hồ hoặc theo người (CR-09).
    public class ServiceType
    {
        public int Id { get; set; }

        public int PropertyId { get; set; }
        public Property? Property { get; set; }

        public string Name { get; set; } = string.Empty;
        public ServiceChargeType ChargeType { get; set; }
        public MeterKind? Meter { get; set; }          // Chỉ có ở điện, nước
        public string Unit { get; set; } = string.Empty;

        // Tự đăng ký cho hợp đồng mới, ví dụ phí rác, wifi chung
        public bool AutoAddToNewContracts { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<ServicePrice> Prices { get; set; } = new();

        // Giá có hiệu lực vào một ngày (BR31)
        public decimal PriceOn(DateTime date) => PriceRowOn(date)?.Price ?? 0;

        public ServicePrice? PriceRowOn(DateTime date) => Prices
            .Where(p => p.EffectiveDate.Date <= date.Date)
            .OrderBy(p => p.EffectiveDate).ThenBy(p => p.Id)
            .LastOrDefault();

        // Cách tính vào một ngày: nước đổi được giữa theo đồng hồ và theo người, theo ngày áp dụng của đơn giá (CR-09)
        public ServiceChargeType ChargeTypeOn(DateTime date) => ChargeTypeOf(PriceRowOn(date));

        public ServiceChargeType ChargeTypeOf(ServicePrice? price) => Meter.HasValue ? price?.ChargeType ?? ChargeType : ChargeType;

        // Có phải ghi số đồng hồ vào ngày đó không
        public bool IsMeteredOn(DateTime date) => Meter.HasValue && ChargeTypeOn(date) == ServiceChargeType.TheoDongHo;

        // Đơn vị của đơn giá: điện, nước "số" hoặc "người"; dịch vụ khác theo khai báo
        public string UnitOf(ServicePrice? price) => !Meter.HasValue ? Unit
            : ChargeTypeOf(price) == ServiceChargeType.TheoNguoi ? "người" : "số";

        public string UnitOn(DateTime date) => UnitOf(PriceRowOn(date));

        public ServicePrice? UpcomingPrice => Prices
            .Where(p => p.EffectiveDate.Date > DateTime.Today)
            .OrderBy(p => p.EffectiveDate).FirstOrDefault();
    }

    // Đơn giá kèm ngày bắt đầu áp dụng (5.1.2)
    public class ServicePrice
    {
        public int Id { get; set; }

        public int ServiceTypeId { get; set; }
        public ServiceType? ServiceType { get; set; }

        public decimal Price { get; set; }
        public DateTime EffectiveDate { get; set; }

        // Chỉ dùng cho nước: theo đồng hồ hoặc theo người từ ngày áp dụng (CR-09). Để trống là theo đồng hồ
        public ServiceChargeType? ChargeType { get; set; }

        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    // Hợp đồng dùng dịch vụ nào, số lượng bao nhiêu (5.1.3)
    public class ServiceRegistration
    {
        public int Id { get; set; }

        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

        public int ServiceTypeId { get; set; }
        public ServiceType? ServiceType { get; set; }

        public int Quantity { get; set; } = 1;          // Chỉ dùng với cách tính theo số lượng
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActiveOn(DateTime date) =>
            StartDate.Date <= date.Date && (EndDate == null || EndDate.Value.Date >= date.Date);
    }

    public enum ServiceChargeType
    {
        TheoDongHo = 0,
        TheoPhong = 1,
        TheoNguoi = 2,
        TheoSoLuong = 3
    }

    public enum MeterKind
    {
        Dien = 0,
        Nuoc = 1
    }
}
