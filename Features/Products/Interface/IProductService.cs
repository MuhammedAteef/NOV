using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Products.Interface;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<List<Product>> GetAllWithCategoryAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product?> GetWithCategoryAsync(int id);
    Task AddAsync(Product product);
    Task<bool> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
}
