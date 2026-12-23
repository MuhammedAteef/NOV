using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.DTO;
using SystemManagementSystem.Features.Invoices.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.PurchaseInvoices;

public class RefundModel : PageModel
{
    private readonly IInvoiceWorkflowService _invoiceWorkflow;

    public RefundModel(IInvoiceWorkflowService invoiceWorkflow)
    {
        _invoiceWorkflow = invoiceWorkflow;
    }

    public PurchaseInvoice Invoice { get; set; } = default!;
    public List<PurchaseInvoiceItem> ExistingItems { get; set; } = new();
    public Dictionary<int, int> PreviouslyRefundedQuantities { get; set; } = new();

    [BindProperty]
    public List<InvoiceLineItemDTO> LineItems { get; set; } = new();

    [BindProperty]
    public string? Notes { get; set; }

    [BindProperty]
    public string RequestKey { get; set; } = "";

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var invoice = await _invoiceWorkflow.GetPurchaseInvoiceDetailsAsync(id.Value);
        if (invoice is null || invoice.IsDeleted)
        {
            return NotFound();
        }

        Invoice = invoice;
        RequestKey = Guid.NewGuid().ToString("N");
        await LoadRefundDataAsync(invoice);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var invoice = await _invoiceWorkflow.GetPurchaseInvoiceDetailsAsync(id);
        if (invoice is null || invoice.IsDeleted)
        {
            return NotFound();
        }

        Invoice = invoice;
        await LoadRefundDataAsync(invoice);
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var refund = await _invoiceWorkflow.CreatePurchaseRefundAsync(
                id,
                LineItems,
                Notes,
                RequestKey);

            TempData["SuccessMessage"] = $"Purchase refund #{refund.Id} recorded.";
            return RedirectToPage("./Show", new { id });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return Page();
        }
    }

    private async Task LoadRefundDataAsync(PurchaseInvoice invoice)
    {
        ExistingItems = invoice.PurchaseInvoiceItems
            .Where(item => !item.IsDeleted)
            .ToList();
        var itemIds = ExistingItems.Select(item => item.PurchaseItemId).ToArray();
        PreviouslyRefundedQuantities =
            await _invoiceWorkflow.GetRefundedPurchaseQuantitiesAsync(itemIds);
    }
}
