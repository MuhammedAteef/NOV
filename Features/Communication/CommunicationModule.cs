using Microsoft.Extensions.DependencyInjection;
using SystemManagementSystem.Features.Communication.Interface;
using SystemManagementSystem.Features.Communication.Service;

namespace SystemManagementSystem.Features.Communication;

public static class CommunicationModule
{
    public static IServiceCollection AddCommunicationModule(this IServiceCollection services)
    {
        services.AddScoped<IEmailService, EmailService>();
        return services;
    }
}
