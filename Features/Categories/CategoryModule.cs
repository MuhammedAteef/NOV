using Microsoft.Extensions.DependencyInjection;
using SystemManagementSystem.Features.Categories.Interface;
using SystemManagementSystem.Features.Categories.Service;

namespace SystemManagementSystem.Features.Categories;

public static class CategoryModule
{
    public static IServiceCollection AddCategoryModule(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        return services;
    }
}
