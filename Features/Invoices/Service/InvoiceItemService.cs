using Microsoft.EntityFrameworkCore;
using SystemManagementSystem.Features.Invoices.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Invoices.Service;

public sealed class InvoiceItemService : IInvoiceItemService
{
    private readonly SalesManagementSystemContext _context;

    public InvoiceItemService(SalesManagementSystemContext context)
    {
        _context = context;
    }

    public Task<List<PurchaseInvoiceItem>> GetPurchaseInvoiceItemsAsync()
    {
        return _context.PurchaseInvoiceItems
            .Include(item => item.Product)
            .Include(item => item.PurchaseInvoice)
            .ToListAsync();
    }

    public Task<List<SalesInvoiceItem>> GetSalesInvoiceItemsAsync()
    {
        return _context.SalesInvoiceItems
            .Include(item => item.Product)
            .Include(item => item.SalesInvoice)
            .ToListAsync();
    }
}
