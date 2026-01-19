using ProjetExamen.DTOs;

namespace ProjetExamen.Services
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardAsync(int lowStockThreshold = 10, int topCount = 10);
    }
}
