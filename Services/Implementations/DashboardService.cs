using NhaTroManagement.Models.Entities;
using static NhaTroManagement.Helpers.DisplayText;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    // Chỉ đọc và sắp xếp dữ liệu đã có để hiển thị, không thay đổi dữ liệu
    public class DashboardService : IDashboardService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IContractRepository _contractRepository;
        private readonly IMeterReadingRepository _meterReadingRepository;

        private const int TimelineMaxRows = 12;

        public DashboardService(
            IRoomRepository roomRepository,
            IInvoiceRepository invoiceRepository,
            IContractRepository contractRepository,
            IMeterReadingRepository meterReadingRepository)
        {
            _roomRepository = roomRepository;
            _invoiceRepository = invoiceRepository;
            _contractRepository = contractRepository;
            _meterReadingRepository = meterReadingRepository;
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var today = DateTime.Today;
            var period = today.ToString("yyyy-MM");

            var rooms = await _roomRepository.GetAllAsync();
            var activeContracts = (await _contractRepository.GetAllAsync())
                .Where(c => c.Status == ContractStatus.Active)
                .ToList();
            var invoices = (await _invoiceRepository.GetAllAsync())
                .Where(i => i.Status != InvoiceStatus.Cancelled)
                .ToList();
            var unpaid = invoices
                .Where(i => i.Status != InvoiceStatus.DaThuDu)
                .OrderBy(i => i.Period)
                .ToList();
            var recordedContractIds = await _meterReadingRepository.GetContractIdsByPeriodAsync(period);

            var thisPeriod = invoices.Where(i => i.Period == period).ToList();

            var model = new DashboardViewModel
            {
                Today = today,
                Period = period,
                PeriodName = PeriodName(period),

                // Cùng cách tính cũ: tiền đã thu của các hóa đơn thuộc kỳ tháng này
                BilledThisPeriod = thisPeriod.Sum(i => i.TotalAmount),
                CollectedThisPeriod = thisPeriod.Sum(i => i.PaidAmount),
                TotalOutstandingDebt = unpaid.Sum(Remaining),
                DebtIncludesOlderPeriods = unpaid.Any(i => i.Period != period)
            };

            foreach (var room in rooms.Where(r => r.Status != RoomStatus.NgungSuDung))
            {
                var contract = activeContracts.FirstOrDefault(c => c.RoomId == room.Id);
                model.Rooms.Add(BuildRoom(room, contract, invoices, recordedContractIds, model));
            }

            model.RoomsOccupied = model.Rooms.Count(r => r.Status == RoomStatus.DangThue);
            model.RoomsAvailable = model.Rooms.Count(r => r.Status == RoomStatus.Trong);
            model.RoomsUnderRepair = model.Rooms.Count(r => r.Status == RoomStatus.DangSuaChua);

            model.Tasks = BuildTasks(activeContracts, invoices, unpaid, recordedContractIds, model);
            model.Timeline = BuildTimeline(activeContracts, today);

            return model;
        }

        private static decimal Remaining(Invoice invoice) => invoice.TotalAmount - invoice.PaidAmount;

        private static bool IsLate(Invoice invoice, DateTime today) => invoice.DueDate.Date < today;

        private static DashboardRoom BuildRoom(
            Room room, Contract? contract, List<Invoice> invoices,
            HashSet<int> recordedContractIds, DashboardViewModel model)
        {
            var row = new DashboardRoom
            {
                RoomCode = room.RoomCode,
                Area = room.Area,
                BaseRent = room.BaseRent,
                // Có hợp đồng hiệu lực thì phòng đang thuê, kể cả khi trạng thái bị sửa tay (lỗi L8)
                Status = contract != null ? RoomStatus.DangThue : room.Status
            };

            var openRoom = new DashboardLink { Text = "Xem phòng", Controller = "Room", Action = "Details", Id = room.Id };
            row.PlateLink = openRoom;

            if (contract == null)
            {
                row.ActionLink = room.Status == RoomStatus.Trong
                    ? new DashboardLink { Text = "Lập hợp đồng", Controller = "Contract", Action = "Create", RoomId = room.Id }
                    : openRoom;
                return row;
            }

            var daysLeft = DaysLeft(contract);

            row.TenantName = contract.Tenant?.FullName;
            row.EndDate = contract.EndDate;
            row.DaysLeft = daysLeft;
            row.IsExpiring = daysLeft <= ExpiryWarningDays;

            var contractInvoices = invoices.Where(i => i.ContractId == contract.Id).ToList();
            var unpaid = contractInvoices
                .Where(i => i.Status != InvoiceStatus.DaThuDu)
                .OrderBy(i => i.Period)
                .ToList();
            var current = contractInvoices.FirstOrDefault(i => i.Period == model.Period);
            var hasLateInvoice = unpaid.Any(i => IsLate(i, model.Today));

            row.Debt = unpaid.Sum(Remaining);
            row.UnpaidPeriods = unpaid.Count;
            row.NextDueDate = unpaid.Count > 0 && !hasLateInvoice ? unpaid.Min(i => i.DueDate) : null;

            if (current == null)
                row.PeriodNote = recordedContractIds.Contains(contract.Id)
                    ? $"Chưa lập hóa đơn {model.PeriodName}"
                    : $"Chưa ghi số {model.PeriodName}";
            else if (current.Status == InvoiceStatus.DaThuDu)
                row.PeriodNote = $"{Capitalize(model.PeriodName)} đã trả đủ";

            // Mỗi phòng một nút, cho việc cần làm nhất
            if (hasLateInvoice)
            {
                row.Urgency = DashboardUrgency.Late;
                row.ActionLink = PayLink(unpaid[0]);
            }
            else if (daysLeft < 0)
            {
                row.Urgency = DashboardUrgency.Late;
                row.ActionLink = new DashboardLink
                {
                    Text = "Xử lý hợp đồng", Controller = "Contract", Action = "Details", Id = contract.Id
                };
            }
            else if (current == null)
            {
                row.Urgency = DashboardUrgency.Normal;
                row.ActionLink = recordedContractIds.Contains(contract.Id)
                    ? InvoiceLink(model.Period)
                    : MeterLink(model.Period);
            }
            else if (unpaid.Count > 0)
            {
                row.Urgency = DashboardUrgency.Normal;
                row.ActionLink = PayLink(unpaid[0]);
            }
            else
            {
                row.ActionLink = new DashboardLink
                {
                    Text = "Xem hóa đơn", Controller = "Invoice", Action = "Details", Id = current.Id
                };
            }

            return row;
        }

        private static DashboardLink PayLink(Invoice invoice) =>
            new() { Text = "Thu tiền", Controller = "Invoice", Action = "Details", Id = invoice.Id };

        private static DashboardLink MeterLink(string period) =>
            new() { Text = "Ghi điện nước", Controller = "MeterReading", Period = period };

        private static DashboardLink InvoiceLink(string period) =>
            new() { Text = "Lập hóa đơn", Controller = "Invoice", Action = "Preview", Period = period };

        // Thứ tự: việc đã trễ (trễ lâu hơn đứng trước), việc của kỳ này, rồi việc sắp tới theo ngày
        private static List<DashboardTask> BuildTasks(
            List<Contract> activeContracts, List<Invoice> invoices, List<Invoice> unpaid,
            HashSet<int> recordedContractIds, DashboardViewModel model)
        {
            var today = model.Today;
            var late = new List<(int Days, DashboardTask Task)>();
            var upcoming = new List<(int Days, DashboardTask Task)>();

            foreach (var invoice in unpaid)
            {
                var days = (invoice.DueDate.Date - today).Days;
                var hasLeft = invoice.Contract?.Status == ContractStatus.Ended;
                var note = days switch
                {
                    < 0 => $"Trễ hạn {-days} ngày",
                    0 => "Đến hạn hôm nay",
                    _ => $"Hạn {invoice.DueDate:dd/MM/yyyy}, còn {days} ngày"
                };
                var task = new DashboardTask
                {
                    RoomLabel = invoice.Contract?.Room?.RoomCode ?? "",
                    Title = $"Thu tiền {PeriodName(invoice.Period)}",
                    Note = hasLeft ? $"{note}, khách cũ {invoice.Contract?.Tenant?.FullName}" : note,
                    IsLate = days < 0,
                    Amount = Remaining(invoice),
                    Link = PayLink(invoice)
                };
                (days < 0 ? late : upcoming).Add((days, task));
            }

            foreach (var contract in activeContracts)
            {
                if (DaysLeft(contract) is not int days || days > ExpiryWarningDays) continue;

                var leaving = contract.RenewalStatus == ContractRenewalStatus.NotRenewing;
                var task = new DashboardTask
                {
                    RoomLabel = contract.Room?.RoomCode ?? "",
                    Title = (days < 0, leaving) switch
                    {
                        (true, true) => "Làm trả phòng",
                        (true, false) => "Gia hạn hoặc làm trả phòng",
                        (false, true) => "Chuẩn bị nhận lại phòng",
                        _ => "Hỏi khách về gia hạn"
                    },
                    Note = days < 0
                        ? $"Hợp đồng quá hạn {-days} ngày"
                        : days == 0 ? "Hợp đồng hết hạn hôm nay"
                        : $"Hợp đồng hết hạn {contract.EndDate:dd/MM/yyyy}, còn {days} ngày",
                    IsLate = days < 0,
                    Link = new DashboardLink
                    {
                        Text = "Mở hợp đồng", Controller = "Contract", Action = "Details", Id = contract.Id
                    }
                };
                (days < 0 ? late : upcoming).Add((days, task));
            }

            // Ghi số và lập hóa đơn đều làm một lần cho nhiều phòng nên gộp thành một việc
            var thisMonth = new List<DashboardTask>();
            var notInvoiced = activeContracts
                .Where(c => !invoices.Any(i => i.ContractId == c.Id && i.Period == model.Period))
                .ToList();
            var needReading = notInvoiced.Where(c => !recordedContractIds.Contains(c.Id)).ToList();
            var needInvoice = notInvoiced.Where(c => recordedContractIds.Contains(c.Id)).ToList();

            if (needReading.Count > 0)
                thisMonth.Add(new DashboardTask
                {
                    RoomLabel = RoomLabel(needReading),
                    Title = $"Ghi số điện nước {model.PeriodName}",
                    Note = "Có chỉ số mới lập được hóa đơn",
                    Link = new DashboardLink { Text = "Ghi số", Controller = "MeterReading", Period = model.Period }
                });
            if (needInvoice.Count > 0)
                thisMonth.Add(new DashboardTask
                {
                    RoomLabel = RoomLabel(needInvoice),
                    Title = $"Lập hóa đơn {model.PeriodName}",
                    Note = "Đã có chỉ số điện nước",
                    Link = InvoiceLink(model.Period)
                });

            return late.OrderBy(x => x.Days).Select(x => x.Task)
                .Concat(thisMonth)
                .Concat(upcoming.OrderBy(x => x.Days).Select(x => x.Task))
                .ToList();
        }

        private static string RoomLabel(List<Contract> contracts) =>
            contracts.Count == 1 ? contracts[0].Room?.RoomCode ?? "" : $"{contracts.Count} phòng";

        private static DashboardTimeline? BuildTimeline(List<Contract> activeContracts, DateTime today)
        {
            if (activeContracts.Count == 0) return null;

            // Nhiều hợp đồng thì chỉ hiện những hợp đồng hết hạn sớm nhất
            var shown = activeContracts
                .OrderBy(c => c.EndDate ?? DateTime.MaxValue)
                .Take(TimelineMaxRows)
                .OrderBy(c => c.Room?.RoomCode)
                .ToList();

            // Trục bắt đầu tối đa 6 tháng trước và kéo dài tối đa 18 tháng sau hôm nay
            var from = Later(shown.Min(c => c.StartDate.Date), today.AddMonths(-6));
            from = new DateTime(from.Year, from.Month, 1);
            if (from > today) from = new DateTime(today.Year, today.Month, 1);

            var lastEnd = shown.Max(c => c.EndDate?.Date) ?? today;
            var to = Earlier(Later(lastEnd, today.AddMonths(3)), today.AddMonths(18));
            to = new DateTime(to.Year, to.Month, 1).AddMonths(1);

            double At(DateTime date) =>
                Math.Clamp((date.Date - from).TotalDays / (to - from).TotalDays * 100, 0, 100);

            return new DashboardTimeline
            {
                From = from,
                To = to.AddDays(-1),
                TodayAt = At(today),
                HiddenCount = activeContracts.Count - shown.Count,
                Terms = shown.Select(c => new DashboardTerm
                {
                    ContractId = c.Id,
                    RoomCode = c.Room?.RoomCode ?? "",
                    EndDate = c.EndDate,
                    Start = At(c.StartDate),
                    End = c.EndDate.HasValue ? At(c.EndDate.Value) : 100,
                    IsOpenEnded = !c.EndDate.HasValue,
                    IsOverdue = c.EndDate?.Date < today
                }).ToList()
            };
        }

        private static DateTime Later(DateTime a, DateTime b) => a > b ? a : b;
        private static DateTime Earlier(DateTime a, DateTime b) => a < b ? a : b;
    }
}
