using Microsoft.Extensions.DependencyInjection;
using SystemManagementSystem.Features.Payments.Interface;
using SystemManagementSystem.Features.Payments.Service;

namespace SystemManagementSystem.Features.Payments;

public static class PaymentModule
{
    public static IServiceCollection AddPaymentModule(this IServiceCollection services)
    {
        services.AddScoped<IPaymentService, PaymentService>();
        return services;
    }
}
