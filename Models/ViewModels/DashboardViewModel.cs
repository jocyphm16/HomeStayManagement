using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalRooms { get; set; }
        public int RoomsOccupied { get; set; }
        public int RoomsAvailable { get; set; }
        public int RoomsUnderRepair { get; set; }

        public decimal RevenueThisMonth { get; set; }
        public decimal TotalOutstandingDebt { get; set; }

        public List<Invoice> UnpaidInvoices { get; set; } = new();
        public List<Contract> ExpiringContracts { get; set; } = new();
    }
}