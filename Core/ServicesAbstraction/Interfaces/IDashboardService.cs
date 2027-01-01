using Shared.Dtos.Dashboard;
using Shared.Dtos.Result;

namespace ServicesAbstraction.Interfaces
{
    public interface IDashboardService
    {
        Task<ApiResponse<DashboardStatsResponse>> GetStatsAsync();
    }
}
