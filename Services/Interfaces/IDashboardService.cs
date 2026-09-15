using NhaTroManagement.Models.ViewModels;

namespace NhaTroManagement.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardDataAsync();
    }
}