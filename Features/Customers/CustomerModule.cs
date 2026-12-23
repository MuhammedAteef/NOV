using Microsoft.Extensions.DependencyInjection;
using SystemManagementSystem.Features.Customers.Interface;
using SystemManagementSystem.Features.Customers.Service;

namespace SystemManagementSystem.Features.Customers;

public static class CustomerModule
{
    public static IServiceCollection AddCustomerModule(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        return services;
    }
}
