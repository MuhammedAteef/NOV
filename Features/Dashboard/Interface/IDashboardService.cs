using SystemManagementSystem.Features.Dashboard;

namespace SystemManagementSystem.Features.Dashboard.Interface;

public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync(DateTime today);
}
