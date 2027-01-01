using Shared.Dtos.Dashboard;

namespace Presentation.Controllers
{
    public class DashboardController(IDashboardService _dashboardService) : ApiBaseController
    {
        [HttpGet("stats")]
        public async Task<ActionResult<ApiResponse<DashboardStatsResponse>>> GetStats()
            => Ok(await _dashboardService.GetStatsAsync());
    }
}
