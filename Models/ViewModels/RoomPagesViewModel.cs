using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Models.ViewModels
{
    public class RoomListItem
    {
        public Room Room { get; set; } = new();
        public Contract? Contract { get; set; } // Hợp đồng đang hiệu lực
        public decimal Debt { get; set; }

        // Có hợp đồng thì phòng đang thuê, kể cả khi trạng thái bị sửa tay (lỗi L8)
        public RoomStatus Status => Contract != null ? RoomStatus.DangThue : Room.Status;
    }

    public class RoomDetailsViewModel : RoomListItem
    {
        public List<Contract> Contracts { get; set; } = new();   // Mới nhất đứng trước
        public List<Invoice> Invoices { get; set; } = new();     // 12 hóa đơn gần nhất
        public List<RoomAsset> Assets { get; set; } = new();
        public List<Repair> Repairs { get; set; } = new();       // Mới nhất đứng trước
        public List<MeterReading> Readings { get; set; } = new(); // Chỉ số điện nước, mới nhất đứng trước
        public ServiceType? Water { get; set; }                   // Để biết lần ghi nào nước tính theo người (CR-09)
    }

    public class TenantListItem
    {
        public Tenant Tenant { get; set; } = new();
        public Contract? Contract { get; set; }     // Hợp đồng đang đứng tên
        public Contract? LivingWith { get; set; }   // Hợp đồng đang ở cùng người khác
        public Room? Room => (Contract ?? LivingWith)?.Room;
        public decimal Debt { get; set; }
    }

    public class TenantDetailsViewModel : TenantListItem
    {
        public List<Contract> Contracts { get; set; } = new();
        public List<ContractOccupant> Stays { get; set; } = new();   // Các lần ở cùng người khác
        public List<Invoice> UnpaidInvoices { get; set; } = new();
    }

    public class ContractDetailsViewModel
    {
        public Contract Contract { get; set; } = new();
        public List<Invoice> UnpaidInvoices { get; set; } = new();
        public decimal Debt => UnpaidInvoices.Sum(i => i.TotalAmount - i.PaidAmount);

        private bool NotRenewing => Contract.RenewalStatus == ContractRenewalStatus.NotRenewing;

        // Phần khách chưa từng nộp so với mức thỏa thuận
        public decimal DepositShort => Math.Max(0, Contract.DepositAmount - Contract.DepositReceived);
        public decimal AdvanceShort => NotRenewing ? 0 : Math.Max(0, Contract.AdvanceAmount - Contract.AdvanceReceived);

        // Số còn ghi thêm được: gồm cả phần tạm ứng đã trừ vào hóa đơn mà khách nộp bù khi đổi ý ở tiếp.
        // Khách không gia hạn thì tạm ứng đang được trừ dần, không thu thêm.
        public decimal DepositTopUp => Math.Max(0, Contract.DepositAmount - Contract.DepositHeld);
        public decimal AdvanceTopUp => NotRenewing ? 0 : Math.Max(0, Contract.AdvanceAmount - Contract.AdvanceHeld);
        public decimal AdvanceUsed => Math.Max(0, Contract.AdvanceReceived - Contract.AdvanceHeld);

        public Handover? MoveIn => Contract.Handovers.FirstOrDefault(h => h.Type == HandoverType.NhanPhong);
        public Handover? MoveOut => Contract.Handovers.FirstOrDefault(h => h.Type == HandoverType.TraPhong);
        public decimal Compensation => MoveOut?.CompensationTotal ?? 0;

        // Số tiền trả lại khách nếu trả phòng hôm nay (BR26). Âm là khách phải trả thêm.
        public decimal Refund => Contract.DepositHeld + Contract.AdvanceHeld - Debt - Compensation;
    }
}
