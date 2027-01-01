using Shared.Dtos.Dashboard;

namespace Services.Implementation
{
    public class DashboardService(IDashboardRepo _dashboardRepo) : IDashboardService
    {
        public async Task<ApiResponse<DashboardStatsResponse>> GetStatsAsync()
        {
            var stats = await _dashboardRepo.GetStatsAsync();
            return ApiResponse<DashboardStatsResponse>.Success(stats, "Statistics retrieved successfully.");
        }
    }
}
