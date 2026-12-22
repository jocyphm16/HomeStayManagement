using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Helpers
{
    // Cách viết tiền, tháng, trạng thái dùng chung cho mọi trang (docs/design/DESIGN_SYSTEM.md, mục 7 và 10)
    public static class DisplayText
    {
        public const int ExpiryWarningDays = 30;

        public record Tag(string Class, string Text);

        public static string Money(decimal value) => value.ToString("N0") + "đ";

        // Giá trị cho ô nhập số và thuộc tính data-*, luôn dùng dấu chấm thập phân
        public static string Invariant(decimal? value) => value?.ToString("0.##########", System.Globalization.CultureInfo.InvariantCulture) ?? "";

        // "2026-12" thành "tháng 12"; khác năm hiện tại thì thêm năm
        public static string PeriodName(string period)
        {
            if (!TryParsePeriod(period, out var month)) return period;
            return month.Year == DateTime.Today.Year ? $"tháng {month.Month}" : $"tháng {month.Month}/{month.Year}";
        }

        // "2026-12" thành "12/2026"
        public static string PeriodShort(string period) =>
            TryParsePeriod(period, out var month) ? $"{month.Month}/{month.Year}" : period;

        public static bool TryParsePeriod(string? period, out DateTime month) =>
            DateTime.TryParseExact(period, "yyyy-MM", null, System.Globalization.DateTimeStyles.None, out month);

        // Kỳ hợp lệ thì giữ, không thì lấy tháng hiện tại
        public static string PeriodOrCurrent(string? period) =>
            TryParsePeriod(period, out var month) ? month.ToString("yyyy-MM") : DateTime.Today.ToString("yyyy-MM");

        public static string ShiftPeriod(string period, int months) =>
            TryParsePeriod(period, out var month) ? month.AddMonths(months).ToString("yyyy-MM") : period;

        public static string Capitalize(string text) =>
            text.Length == 0 ? text : char.ToUpper(text[0]) + text[1..];

        public static string ItemName(InvoiceItemType type) => type switch
        {
            InvoiceItemType.Rent => "Tiền phòng",
            InvoiceItemType.Electricity => "Điện",
            InvoiceItemType.Water => "Nước",
            InvoiceItemType.Service => "Dịch vụ",
            InvoiceItemType.Other => "Phí khác",
            InvoiceItemType.Discount => "Giảm trừ",
            InvoiceItemType.Repair => "Sửa chữa",
            _ => type.ToString()
        };

        public static Tag InvoiceTag(Invoice invoice)
        {
            if (invoice.Status == InvoiceStatus.Cancelled) return new("tag-plain", "Đã hủy");
            if (invoice.Status == InvoiceStatus.DaThuDu) return new("tag-plain", "Đã thu đủ");

            var days = (invoice.DueDate.Date - DateTime.Today).Days;
            if (days < 0) return new("tag-danger", $"Trễ hạn {-days} ngày");

            var state = invoice.Status == InvoiceStatus.ThuMotPhan ? "Thu một phần" : "Chờ thu";
            return new("tag-attention", days == 0 ? $"{state}, hạn hôm nay" : $"{state}, còn {days} ngày");
        }

        public static int? DaysLeft(Contract contract) =>
            contract.EndDate.HasValue ? (contract.EndDate.Value.Date - DateTime.Today).Days : null;

        public static Tag ContractTag(Contract contract)
        {
            if (contract.Status == ContractStatus.Ended) return new("tag-plain", "Đã kết thúc");
            return DaysLeft(contract) switch
            {
                < 0 and var days => new("tag-danger", $"Quá hạn {-days} ngày"),
                0 => new("tag-attention", "Hết hạn hôm nay"),
                <= ExpiryWarningDays and var days => new("tag-attention", $"Còn {days} ngày"),
                _ => new("tag-plain", "Đang hiệu lực")
            };
        }

        public static string MethodName(PaymentMethod? method) => method switch
        {
            PaymentMethod.TienMat => "Tiền mặt",
            PaymentMethod.ChuyenKhoan => "Chuyển khoản",
            _ => "Chưa rõ"
        };

        // Đỏ chỉ dùng cho thứ đang hỏng, mất (docs/design/DESIGN_SYSTEM.md, mục màu)
        public static Tag AssetTag(AssetCondition condition) => condition switch
        {
            AssetCondition.Hong => new("tag-danger", "Hỏng"),
            AssetCondition.Mat => new("tag-danger", "Mất"),
            _ => new("tag-plain", "Tốt")
        };

        public static string ConditionName(AssetCondition condition) => condition switch
        {
            AssetCondition.Hong => "Hỏng",
            AssetCondition.Mat => "Mất",
            _ => "Tốt"
        };

        public static Tag RepairTag(Repair repair) => repair.Status switch
        {
            RepairStatus.MoiGhi => new("tag-solid", "Chưa làm"),
            RepairStatus.DangLam when repair.ScheduledDate < DateTime.Today => new("tag-danger", $"Quá hẹn {repair.ScheduledDate:dd/MM}"),
            RepairStatus.DangLam when repair.ScheduledDate == DateTime.Today => new("tag-attention", "Hẹn hôm nay"),
            RepairStatus.DangLam => new("tag-solid", repair.ScheduledDate.HasValue ? $"Hẹn {repair.ScheduledDate:dd/MM}" : "Đang làm"),
            RepairStatus.HoanThanh => new("tag-plain", "Đã xong"),
            _ => new("tag-plain", "Đã hủy")
        };

        public static string PayerName(RepairPayer? payer) => payer switch
        {
            RepairPayer.ChuTro => "Chủ trọ chịu",
            RepairPayer.Khach => "Khách chịu",
            _ => "Không tốn tiền"
        };

        public static string ChargeTypeName(ServiceChargeType type) => type switch
        {
            ServiceChargeType.TheoDongHo => "Theo đồng hồ",
            ServiceChargeType.TheoPhong => "Theo phòng",
            ServiceChargeType.TheoNguoi => "Theo số người ở",
            _ => "Theo số lượng"
        };

        // "3.800đ mỗi số", "100.000đ mỗi người", "150.000đ mỗi phòng"
        public static string PriceText(decimal price, string? unit) => $"{Money(price)} mỗi {unit ?? "tháng"}";

        public static string FundName(HeldMoneyFund fund) => fund == HeldMoneyFund.Coc ? "Tiền cọc" : "Tạm ứng";

        public static string HeldKindName(HeldMoneyKind kind) => kind switch
        {
            HeldMoneyKind.Thu => "Khách nộp",
            HeldMoneyKind.TruVaoHoaDon => "Trừ vào hóa đơn",
            HeldMoneyKind.TraPhong => "Tất toán khi trả phòng",
            _ => "Số dư chuyển từ dữ liệu cũ"
        };

        // Các ý thay đổi của một lần gia hạn hoặc đổi điều khoản
        public static List<string> ChangeLines(ContractChange change)
        {
            var lines = new List<string>();
            if (change.NewEndDate.HasValue)
                lines.Add($"Hết hạn: {change.OldEndDate?.ToString("dd/MM/yyyy") ?? "không thời hạn"} thành {change.NewEndDate:dd/MM/yyyy}");
            if (change.NewRentPrice.HasValue)
                lines.Add($"Giá thuê: {Money(change.OldRentPrice ?? 0)} thành {Money(change.NewRentPrice.Value)}, áp dụng từ {RentStartName(change.RentEffectiveDate)}");
            if (change.NewDepositAmount.HasValue)
                lines.Add($"Mức cọc: {Money(change.OldDepositAmount ?? 0)} thành {Money(change.NewDepositAmount.Value)}");
            return lines;
        }

        // Giá mới tính từ tháng đầu tiên bắt đầu vào hoặc sau ngày hiệu lực
        public static string RentStartName(DateTime? effectiveDate)
        {
            if (effectiveDate is not { } date) return "";
            var month = date.Day == 1 ? date : new DateTime(date.Year, date.Month, 1).AddMonths(1);
            return PeriodName(month.ToString("yyyy-MM"));
        }

        public static Tag RoomTag(RoomStatus status) => status switch
        {
            RoomStatus.DangThue => new("tag-solid", "Đang thuê"),
            RoomStatus.DangSuaChua => new("tag-plain", "Đang sửa chữa"),
            RoomStatus.NgungSuDung => new("tag-plain", "Ngừng sử dụng"),
            _ => new("tag-plain", "Trống")
        };

        public static string PlateClass(string roomCode, RoomStatus status)
        {
            var kind = status switch
            {
                RoomStatus.Trong => "plate plate-vacant",
                RoomStatus.DangSuaChua or RoomStatus.NgungSuDung => "plate plate-repair",
                _ => "plate"
            };
            return roomCode.Length > 6 ? kind + " plate-long" : kind;
        }
    }
}
