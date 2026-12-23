using Microsoft.Extensions.DependencyInjection;
using SystemManagementSystem.Features.Inventory.Interface;
using SystemManagementSystem.Features.Inventory.Service;

namespace SystemManagementSystem.Features.Inventory;

public static class InventoryModule
{
    public static IServiceCollection AddInventoryModule(this IServiceCollection services)
    {
        services.AddScoped<IInventoryService, InventoryService>();
        return services;
    }
}
