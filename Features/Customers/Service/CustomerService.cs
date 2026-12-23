using Microsoft.EntityFrameworkCore;
using SystemManagementSystem.Features.Customers.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Customers.Service;

public sealed class CustomerService : ICustomerService
{
    private readonly SalesManagementSystemContext _context;

    public CustomerService(SalesManagementSystemContext context)
    {
        _context = context;
    }

    public Task<List<Customer>> GetAllWithUserAsync()
    {
        return _context.Customers.Include(customer => customer.User).ToListAsync();
    }

    public Task<Customer?> GetWithUserAsync(int id)
    {
        return _context.Customers
            .Include(customer => customer.User)
            .FirstOrDefaultAsync(customer => customer.CustomerId == id);
    }

    public Task<Customer?> GetByIdAsync(int id)
    {
        return _context.Customers.FindAsync(id).AsTask();
    }

    public async Task<Dictionary<int, decimal>> GetInvoiceTotalsAsync()
    {
        var invoices = await _context.SalesInvoices
            .Where(invoice => !invoice.IsDeleted)
            .Select(invoice => new { invoice.SalesInvoiceId, invoice.CustomerId, invoice.TotalAmount })
            .ToListAsync();
        var refundsByInvoice = await _context.SalesReturns
            .Where(salesReturn => salesReturn.Status == ReturnStatus.Completed)
            .GroupBy(salesReturn => salesReturn.InvoiceId)
            .ToDictionaryAsync(group => group.Key, group => group.Sum(salesReturn => salesReturn.TotalAmount));

        return invoices
            .GroupBy(invoice => invoice.CustomerId)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(invoice =>
                    invoice.TotalAmount - refundsByInvoice.GetValueOrDefault(invoice.SalesInvoiceId)));
    }

    public async Task AddAsync(Customer customer)
    {
        await _context.Customers.AddAsync(customer);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Customer updatedCustomer)
    {
        var customer = await GetWithUserAsync(updatedCustomer.CustomerId);
        if (customer is null)
        {
            return false;
        }

        customer.User.UserName = updatedCustomer.User.UserName;
        customer.User.Phone = updatedCustomer.User.Phone;
        customer.User.Email = updatedCustomer.User.Email;
        customer.User.Address = updatedCustomer.User.Address;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await GetByIdAsync(id);
        if (customer is null)
        {
            return false;
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return true;
    }
}
