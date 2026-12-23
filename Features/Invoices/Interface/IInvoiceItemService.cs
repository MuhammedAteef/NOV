using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Invoices.Interface;

public interface IInvoiceItemService
{
    Task<List<PurchaseInvoiceItem>> GetPurchaseInvoiceItemsAsync();
    Task<List<SalesInvoiceItem>> GetSalesInvoiceItemsAsync();
}
