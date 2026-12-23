using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Features.Invoices.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.SalesInvoiceItems;

public class IndexModel : PageModel
{
    private readonly IInvoiceItemService _invoiceItemService;
    public List<SalesInvoiceItem> allSalesInvoiceItems = new List<SalesInvoiceItem>();

    public IndexModel(IInvoiceItemService invoiceItemService)
    {
        _invoiceItemService = invoiceItemService;
    }

    public async Task OnGetAsync()
    {
        allSalesInvoiceItems = await _invoiceItemService.GetSalesInvoiceItemsAsync();
    }
}
