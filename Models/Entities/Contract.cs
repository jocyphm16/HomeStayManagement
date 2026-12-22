namespace NhaTroManagement.Models.Entities
{
    public class Contract
    {
        public int Id { get; set; }

        public int RoomId { get; set; }
        public Room? Room { get; set; }

        // Người đại diện, đứng tên hợp đồng
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ActualEndDate { get; set; }

        // Giá lúc ký. Giá của từng tháng lấy qua RentPriceFor vì có thể đổi khi gia hạn.
        public decimal RentPrice { get; set; }

        // Mức cọc và tạm ứng hai bên thỏa thuận. Số thực nhận nằm ở HeldMoney.
        public decimal DepositAmount { get; set; }
        public decimal AdvanceAmount { get; set; }

        // Ghi lúc trả phòng: tiền đền bù đã trừ và số tiền hoàn cho khách (âm là khách trả thêm)
        public decimal? CompensationAmount { get; set; }
        public decimal? RefundAmount { get; set; }

        public ContractStatus Status { get; set; } = ContractStatus.Active;
        public ContractRenewalStatus RenewalStatus { get; set; } = ContractRenewalStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<ContractChange> Changes { get; set; } = new();
        public List<ContractOccupant> Occupants { get; set; } = new();
        public List<HeldMoneyEntry> HeldMoney { get; set; } = new();
        public List<Handover> Handovers { get; set; } = new();
        public List<ServiceRegistration> Services { get; set; } = new();

        // Số đang giữ: đã nhận, trừ phần đã trừ vào hóa đơn hoặc đã tất toán
        public decimal DepositHeld => Held(HeldMoneyFund.Coc);
        public decimal AdvanceHeld => Held(HeldMoneyFund.TamUng);

        // Số khách đã nộp, chưa trừ gì
        public decimal DepositReceived => Received(HeldMoneyFund.Coc);
        public decimal AdvanceReceived => Received(HeldMoneyFund.TamUng);

        // Giá mới tính từ tháng đầu tiên bắt đầu vào hoặc sau ngày hiệu lực, không tách hai giá trong một tháng (BR23)
        public decimal RentPriceFor(DateTime date)
        {
            var month = new DateTime(date.Year, date.Month, 1);
            return Changes
                .Where(c => c.NewRentPrice.HasValue && c.RentEffectiveDate <= month)
                .OrderBy(c => c.RentEffectiveDate).ThenBy(c => c.Id)
                .LastOrDefault()?.NewRentPrice ?? RentPrice;
        }

        // Giá đang áp dụng; hợp đồng đã kết thúc thì là giá tháng cuối
        public decimal CurrentRentPrice => RentPriceFor(ActualEndDate ?? DateTime.Today);

        // Lần đổi giá đã thỏa thuận nhưng chưa tới tháng áp dụng
        public ContractChange? UpcomingRentChange => Changes
            .Where(c => c.NewRentPrice.HasValue && c.RentEffectiveDate > DateTime.Today)
            .OrderBy(c => c.RentEffectiveDate).LastOrDefault();

        // Số người ở vào một ngày, gồm cả người đại diện
        public int OccupantCountOn(DateTime date) => 1 + Occupants.Count(o => o.IsPresentOn(date));

        private decimal Received(HeldMoneyFund fund) =>
            HeldMoney.Where(e => e.Fund == fund && e.CancelledAt == null
                                 && e.Kind is HeldMoneyKind.Thu or HeldMoneyKind.DieuChinh).Sum(e => e.Amount);

        private decimal Held(HeldMoneyFund fund) =>
            HeldMoney.Where(e => e.Fund == fund && e.CancelledAt == null).Sum(e => e.Amount);
    }
}
