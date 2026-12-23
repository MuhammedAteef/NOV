using Microsoft.Extensions.DependencyInjection;
using SystemManagementSystem.Features.Dashboard.Interface;
using SystemManagementSystem.Features.Dashboard.Service;

namespace SystemManagementSystem.Features.Dashboard;

public static class DashboardModule
{
    public static IServiceCollection AddDashboardModule(this IServiceCollection services)
    {
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}
