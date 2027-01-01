namespace Shared.Dtos.Dashboard;

public sealed record DashboardStatsResponse(
    int TotalDonors,
    int TotalCompletedDonations,
    int TotalRecipients,
    int TotalUsers,
    int TotalHospitals);
