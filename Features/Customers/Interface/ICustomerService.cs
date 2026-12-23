using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Customers.Interface;

public interface ICustomerService
{
    Task<List<Customer>> GetAllWithUserAsync();
    Task<Customer?> GetWithUserAsync(int id);
    Task<Customer?> GetByIdAsync(int id);
    Task<Dictionary<int, decimal>> GetInvoiceTotalsAsync();
    Task AddAsync(Customer customer);
    Task<bool> UpdateAsync(Customer customer);
    Task<bool> DeleteAsync(int id);
}
