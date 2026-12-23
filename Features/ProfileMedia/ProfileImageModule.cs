using Microsoft.Extensions.DependencyInjection;
using SystemManagementSystem.Features.ProfileMedia.Interface;
using SystemManagementSystem.Features.ProfileMedia.Service;

namespace SystemManagementSystem.Features.ProfileMedia;

public static class ProfileImageModule
{
    public static IServiceCollection AddProfileImageModule(this IServiceCollection services)
    {
        services.AddScoped<IProfileImageService, ProfileImageService>();
        return services;
    }
}
