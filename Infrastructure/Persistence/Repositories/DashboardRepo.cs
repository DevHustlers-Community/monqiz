using Shared.Dtos.Dashboard;

namespace Persistence.Repositories
{
    public class DashboardRepo(MonqizDbContext _dbContext) : IDashboardRepo
    {
        public async Task<DashboardStatsResponse> GetStatsAsync()
        {
            var completedAcceptances = _dbContext.Set<RequestAcceptance>()
                .AsNoTracking()
                .Where(a => a.AcceptanceStatus == DonationStatus.Completed);

            var totalDonors = await completedAcceptances
                .Select(a => a.UserId)
                .Distinct()
                .CountAsync();

            var totalCompletedDonations = await completedAcceptances.CountAsync();

            var totalRecipients = await completedAcceptances
                .Select(a => a.Request.CreatorUserId)
                .Distinct()
                .CountAsync();

            var totalUsers = await _dbContext.Users
                .AsNoTracking()
                .CountAsync();

            var totalHospitals = await _dbContext.Hospitals
                .AsNoTracking()
                .CountAsync(h => !h.IsDeleted && h.Status == HospitalStatus.Accepted);

            return new DashboardStatsResponse(
                totalDonors,
                totalCompletedDonations,
                totalRecipients,
                totalUsers,
                totalHospitals);
        }
    }
}
