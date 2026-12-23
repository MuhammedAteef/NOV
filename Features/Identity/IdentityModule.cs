using Microsoft.Extensions.DependencyInjection;
using SystemManagementSystem.Features.Identity.Interface;
using SystemManagementSystem.Features.Identity.Service;

namespace SystemManagementSystem.Features.Identity;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
