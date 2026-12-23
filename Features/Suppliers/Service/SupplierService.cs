using Microsoft.EntityFrameworkCore;
using SystemManagementSystem.Features.Suppliers.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Suppliers.Service;

public sealed class SupplierService : ISupplierService
{
    private readonly SalesManagementSystemContext _context;

    public SupplierService(SalesManagementSystemContext context)
    {
        _context = context;
    }

    public Task<List<Supplier>> GetAllWithUserAsync()
    {
        return _context.Suppliers.Include(supplier => supplier.User).ToListAsync();
    }

    public Task<Supplier?> GetWithUserAsync(int id)
    {
        return _context.Suppliers
            .Include(supplier => supplier.User)
            .FirstOrDefaultAsync(supplier => supplier.SupplierId == id);
    }

    public Task<Supplier?> GetByIdAsync(int id)
    {
        return _context.Suppliers.FindAsync(id).AsTask();
    }

    public async Task AddAsync(Supplier supplier)
    {
        await _context.Suppliers.AddAsync(supplier);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Supplier updatedSupplier)
    {
        var supplier = await GetWithUserAsync(updatedSupplier.SupplierId);
        if (supplier is null)
        {
            return false;
        }

        supplier.User.UserName = updatedSupplier.User.UserName;
        supplier.User.Phone = updatedSupplier.User.Phone;
        supplier.User.Email = updatedSupplier.User.Email;
        supplier.User.Address = updatedSupplier.User.Address;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var supplier = await GetByIdAsync(id);
        if (supplier is null)
        {
            return false;
        }

        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();
        return true;
    }
}
