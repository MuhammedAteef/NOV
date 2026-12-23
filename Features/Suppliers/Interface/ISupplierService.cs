using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Suppliers.Interface;

public interface ISupplierService
{
    Task<List<Supplier>> GetAllWithUserAsync();
    Task<Supplier?> GetWithUserAsync(int id);
    Task<Supplier?> GetByIdAsync(int id);
    Task AddAsync(Supplier supplier);
    Task<bool> UpdateAsync(Supplier supplier);
    Task<bool> DeleteAsync(int id);
}
