using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IContractRepository _contractRepository;

        private const int ExpiryWarningDays = 30; // BR đã chốt ở Phase 1: cảnh báo trước 15-30 ngày

        public DashboardService(
            IRoomRepository roomRepository,
            IInvoiceRepository invoiceRepository,
            IContractRepository contractRepository)
        {
            _roomRepository = roomRepository;
            _invoiceRepository = invoiceRepository;
            _contractRepository = contractRepository;
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var model = new DashboardViewModel();

            // ----- Số liệu Phòng -----
            var rooms = await _roomRepository.GetAllAsync();
            model.TotalRooms = rooms.Count;
            model.RoomsOccupied = rooms.Count(r => r.Status == RoomStatus.DangThue);
            model.RoomsAvailable = rooms.Count(r => r.Status == RoomStatus.Trong);
            model.RoomsUnderRepair = rooms.Count(r => r.Status == RoomStatus.DangSuaChua);

            // ----- Công nợ + Hóa đơn chưa thu -----
            var unpaidInvoices = await _invoiceRepository.GetAllUnpaidAsync();
            model.UnpaidInvoices = unpaidInvoices;
            model.TotalOutstandingDebt = unpaidInvoices.Sum(i => i.TotalAmount - i.PaidAmount);

            // ----- Doanh thu tháng hiện tại (tổng đã thu của các hóa đơn thuộc kỳ tháng này) -----
            var currentPeriod = DateTime.Today.ToString("yyyy-MM");
            var allInvoices = await _invoiceRepository.GetAllAsync();
            model.RevenueThisMonth = allInvoices
                .Where(i => i.Period == currentPeriod)
                .Sum(i => i.PaidAmount);

            // ----- FR-12: Cảnh báo hợp đồng sắp hết hạn -----
            var allContracts = await _contractRepository.GetAllAsync();
            var today = DateTime.Today;
            model.ExpiringContracts = allContracts
                .Where(c => c.Status == ContractStatus.Active
                            && c.EndDate.HasValue
                            && c.EndDate.Value >= today
                            && (c.EndDate.Value - today).TotalDays <= ExpiryWarningDays)
                .OrderBy(c => c.EndDate)
                .ToList();

            return model;
        }
    }
}