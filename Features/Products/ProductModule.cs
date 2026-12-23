using Microsoft.Extensions.DependencyInjection;
using SystemManagementSystem.Features.Products.Interface;
using SystemManagementSystem.Features.Products.Service;

namespace SystemManagementSystem.Features.Products;

public static class ProductModule
{
    public static IServiceCollection AddProductModule(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
