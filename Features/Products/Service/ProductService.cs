using Microsoft.EntityFrameworkCore;
using SystemManagementSystem.Features.Products.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Products.Service;

public sealed class ProductService : IProductService
{
    private readonly SalesManagementSystemContext _context;

    public ProductService(SalesManagementSystemContext context)
    {
        _context = context;
    }

    public Task<List<Product>> GetAllAsync()
    {
        return _context.Products.ToListAsync();
    }

    public Task<List<Product>> GetAllWithCategoryAsync()
    {
        return _context.Products.Include(product => product.Category).ToListAsync();
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        return _context.Products.FindAsync(id).AsTask();
    }

    public Task<Product?> GetWithCategoryAsync(int id)
    {
        return _context.Products
            .Include(product => product.Category)
            .SingleOrDefaultAsync(product => product.ProductId == id);
    }

    public async Task AddAsync(Product product)
    {
        product.StockQuantity = 0;
        product.SellingPrice = Math.Round(product.PurchasePrice * 1.30m, 2);
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Product updatedProduct)
    {
        var product = await _context.Products.FindAsync(updatedProduct.ProductId);
        if (product is null)
        {
            return false;
        }

        product.Name = updatedProduct.Name;
        product.Description = updatedProduct.Description;
        product.CategoryId = updatedProduct.CategoryId;
        product.PurchasePrice = updatedProduct.PurchasePrice;
        product.SellingPrice = updatedProduct.SellingPrice;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return false;
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }
}
