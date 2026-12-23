using Microsoft.Extensions.DependencyInjection;
using SystemManagementSystem.Features.Suppliers.Interface;
using SystemManagementSystem.Features.Suppliers.Service;

namespace SystemManagementSystem.Features.Suppliers;

public static class SupplierModule
{
    public static IServiceCollection AddSupplierModule(this IServiceCollection services)
    {
        services.AddScoped<ISupplierService, SupplierService>();
        return services;
    }
}
