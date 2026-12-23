using Microsoft.EntityFrameworkCore;
using SystemManagementSystem.Features.Categories.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Categories.Service;

public sealed class CategoryService : ICategoryService
{
    private readonly SalesManagementSystemContext _context;

    public CategoryService(SalesManagementSystemContext context)
    {
        _context = context;
    }

    public Task<List<Category>> GetAllAsync()
    {
        return _context.Categories.ToListAsync();
    }

    public Task<Category?> GetByIdAsync(int id)
    {
        return _context.Categories.FindAsync(id).AsTask();
    }

    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Category updatedCategory)
    {
        var category = await _context.Categories.FindAsync(updatedCategory.CategoryId);
        if (category is null)
        {
            return false;
        }

        category.Name = updatedCategory.Name;
        category.Description = updatedCategory.Description;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category is null)
        {
            return false;
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return true;
    }
}
