using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Features.Invoices.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.PurchaseInvoiceItems;

public class IndexModel : PageModel
{
    private readonly IInvoiceItemService _invoiceItemService;
    public List<PurchaseInvoiceItem> allPurchaseInvoiceItems = new List<PurchaseInvoiceItem>();

    public IndexModel(IInvoiceItemService invoiceItemService)
    {
        _invoiceItemService = invoiceItemService;
    }

    public async Task OnGetAsync()
    {
        allPurchaseInvoiceItems = await _invoiceItemService.GetPurchaseInvoiceItemsAsync();
    }
}
