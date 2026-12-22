using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Models.ViewModels
{
    public class DashboardViewModel
    {
        public DateTime Today { get; set; }
        public string PeriodName { get; set; } = string.Empty; // "tháng 12"
        public string Period { get; set; } = string.Empty;     // "2026-12"

        public int RoomsOccupied { get; set; }
        public int RoomsAvailable { get; set; }
        public int RoomsUnderRepair { get; set; }

        public decimal BilledThisPeriod { get; set; }
        public decimal CollectedThisPeriod { get; set; }
        public decimal TotalOutstandingDebt { get; set; }
        public bool DebtIncludesOlderPeriods { get; set; }

        public List<DashboardRoom> Rooms { get; set; } = new();
        public List<DashboardTask> Tasks { get; set; } = new();
        public DashboardTimeline? Timeline { get; set; }
    }

    // Nơi một nút hoặc một dòng dẫn tới
    public class DashboardLink
    {
        public string Text { get; set; } = string.Empty;
        public string Controller { get; set; } = string.Empty;
        public string Action { get; set; } = "Index";
        public int? Id { get; set; }
        public string? Period { get; set; }
        public int? RoomId { get; set; }
    }

    public enum DashboardUrgency
    {
        None = 0,     // Không có việc phải làm
        Normal = 1,   // Có việc, chưa trễ
        Late = 2      // Đã trễ
    }

    public class DashboardRoom
    {
        public string RoomCode { get; set; } = string.Empty;
        public RoomStatus Status { get; set; }
        public decimal Area { get; set; }
        public decimal BaseRent { get; set; }

        public string? TenantName { get; set; }
        public DateTime? EndDate { get; set; }
        public int? DaysLeft { get; set; }          // Âm là đã quá hạn, null là không có ngày kết thúc
        public bool IsExpiring { get; set; }

        public decimal Debt { get; set; }
        public int UnpaidPeriods { get; set; }
        public DateTime? NextDueDate { get; set; }  // Có giá trị khi còn nợ mà chưa hóa đơn nào trễ hạn
        public string? PeriodNote { get; set; }     // "Tháng 12 đã trả đủ", "Chưa ghi số tháng 12"

        public DashboardUrgency Urgency { get; set; }
        public DashboardLink PlateLink { get; set; } = new();
        public DashboardLink ActionLink { get; set; } = new();
    }

    public class DashboardTask
    {
        public string RoomLabel { get; set; } = string.Empty; // "P102" hoặc "3 phòng"
        public string Title { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public bool IsLate { get; set; }
        public decimal? Amount { get; set; }
        public DashboardLink Link { get; set; } = new();
    }

    // Vị trí trên trục tính theo phần trăm, từ 0 đến 100
    public class DashboardTimeline
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public double TodayAt { get; set; }
        public int HiddenCount { get; set; }
        public List<DashboardTerm> Terms { get; set; } = new();
    }

    public class DashboardTerm
    {
        public int ContractId { get; set; }
        public string RoomCode { get; set; } = string.Empty;
        public DateTime? EndDate { get; set; }
        public double Start { get; set; }
        public double End { get; set; }
        public bool IsOpenEnded { get; set; }
        public bool IsOverdue { get; set; }
    }
}
