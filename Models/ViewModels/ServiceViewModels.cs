using System.ComponentModel.DataAnnotations;
using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Models.ViewModels
{
    public class ServiceTypeInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên dịch vụ")]
        [StringLength(60, ErrorMessage = "Tên dài quá 60 ký tự")]
        [Display(Name = "Tên dịch vụ")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Cách tính")]
        public ServiceChargeType ChargeType { get; set; } = ServiceChargeType.TheoPhong;

        [StringLength(20, ErrorMessage = "Dài quá 20 ký tự")]
        [Display(Name = "Đơn vị")]
        public string? Unit { get; set; }

        [Display(Name = "Tự thêm vào hợp đồng mới")]
        public bool AutoAddToNewContracts { get; set; }

        // Chỉ dùng khi thêm mới
        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá không hợp lệ")]
        [Display(Name = "Đơn giá")]
        public decimal? Price { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Áp dụng từ ngày")]
        public DateTime EffectiveDate { get; set; } = DateTime.Today;

        public bool IsMetered { get; set; }
        public MeterKind? Meter { get; set; }
    }

    public class ServicePriceInput
    {
        // Chỉ dùng cho nước: theo đồng hồ hoặc theo người (CR-09)
        [Display(Name = "Cách tính")]
        public ServiceChargeType? ChargeType { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập đơn giá")]
        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá không hợp lệ")]
        [Display(Name = "Đơn giá mới")]
        public decimal? Price { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Áp dụng từ ngày")]
        public DateTime EffectiveDate { get; set; } = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(1);

        [StringLength(200, ErrorMessage = "Ghi chú dài quá 200 ký tự")]
        [Display(Name = "Ghi chú")]
        public string? Note { get; set; }
    }

    public class ServiceCatalogViewModel
    {
        public List<ServiceType> Types { get; set; } = new();
        public Dictionary<int, int> ActiveContracts { get; set; } = new();
    }

    public class ServiceDetailsViewModel
    {
        public ServiceType Type { get; set; } = new();
        public List<ServiceRegistration> Registrations { get; set; } = new();
        public List<Contract> AvailableContracts { get; set; } = new();   // Hợp đồng chưa dùng dịch vụ này
        public ServicePriceInput NewPrice { get; set; } = new();
    }

    // Đăng ký dịch vụ cho hợp đồng (5.1.3)
    public class RegistrationInput
    {
        public int ContractId { get; set; }
        public int ServiceTypeId { get; set; }
        public int Quantity { get; set; } = 1;
        public DateTime? StartDate { get; set; }
    }

    // Sửa chỉ số ghi sai (5.2.2)
    public class MeterAdjustInput
    {
        public int Id { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Chỉ số không hợp lệ")]
        public decimal ElectricityOld { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Chỉ số không hợp lệ")]
        public decimal ElectricityNew { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Chỉ số không hợp lệ")]
        public decimal WaterOld { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Chỉ số không hợp lệ")]
        public decimal WaterNew { get; set; }

        [Required(ErrorMessage = "Ghi lý do sửa")]
        [StringLength(200, ErrorMessage = "Lý do dài quá 200 ký tự")]
        [Display(Name = "Lý do sửa")]
        public string? Reason { get; set; }

        public MeterReading? Reading { get; set; }
        public bool CanEditOld { get; set; }       // Lần ghi đầu tiên của phòng
        public bool WaterMetered { get; set; } = true;   // Nước tính theo người thì không sửa số nước (CR-09)
        public string? Blocker { get; set; }        // Lý do không sửa được
    }

    public class ServiceLine
    {
        public int ServiceTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount => Quantity * UnitPrice;
        public string Basis { get; set; } = string.Empty;   // "2 người", "2 xe", "phòng"
    }
}
