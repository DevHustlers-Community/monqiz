using Shared.Dtos.Dashboard;

namespace Domain.Interfaces
{
    public interface IDashboardRepo
    {
        Task<DashboardStatsResponse> GetStatsAsync();
    }
}
