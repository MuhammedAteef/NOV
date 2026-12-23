using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.DTO;
using SystemManagementSystem.Features.Invoices.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.SalesInvoices;

public class EditModel : PageModel
{
    private readonly IInvoiceWorkflowService _invoiceWorkflow;

    public EditModel(IInvoiceWorkflowService invoiceWorkflow)
    {
        _invoiceWorkflow = invoiceWorkflow;
    }

    public SalesInvoice Invoice { get; set; } = default!;

    [BindProperty]
    public List<InvoiceLineItemDTO> LineItems { get; set; } = new();

    [BindProperty]
    public string? ReturnReason { get; set; }

    [BindProperty]
    public string RequestKey { get; set; } = "";

    public List<SalesInvoiceItem> ExistingItems { get; set; } = new();

    public Dictionary<int, int> PreviouslyReturnedQuantities { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var invoice = await _invoiceWorkflow.GetSalesInvoiceDetailsAsync(id.Value);
        if (invoice is null || invoice.IsDeleted)
        {
            return NotFound();
        }

        Invoice = invoice;
        RequestKey = Guid.NewGuid().ToString("N");
        await LoadReturnDataAsync(invoice);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var invoice = await _invoiceWorkflow.GetSalesInvoiceDetailsAsync(id);
        if (invoice is null || invoice.IsDeleted)
        {
            return NotFound();
        }

        Invoice = invoice;
        await LoadReturnDataAsync(invoice);

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var salesReturn = await _invoiceWorkflow.CreateSalesReturnAsync(
                id,
                LineItems,
                ReturnReason,
                RequestKey);

            TempData["SuccessMessage"] = $"Sales refund #{salesReturn.Id} completed in cash.";
            return RedirectToPage("./Show", new { id });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return Page();
        }
    }

    private async Task LoadReturnDataAsync(SalesInvoice invoice)
    {
        ExistingItems = invoice.SalesInvoiceItems
            .Where(item => !item.IsDeleted)
            .ToList();

        var invoiceItemIds = ExistingItems.Select(item => item.SalesItemId).ToArray();
        PreviouslyReturnedQuantities =
            await _invoiceWorkflow.GetReturnedSalesQuantitiesAsync(invoiceItemIds);
    }
}
