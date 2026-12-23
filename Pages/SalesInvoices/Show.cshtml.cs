using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Features.Invoices.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.SalesInvoices;

public class ShowModel : PageModel
{
    private readonly IInvoiceWorkflowService _invoiceWorkflow;

    public ShowModel(IInvoiceWorkflowService invoiceWorkflow)
    {
        _invoiceWorkflow = invoiceWorkflow;
    }

    public SalesInvoice Invoice { get; set; } = default!;
    public List<SalesInvoiceItem> LineItems { get; set; } = new();
    public List<Payment> Payments { get; set; } = new();
    public List<SalesReturn> Returns { get; set; } = new();
    public decimal TotalPaid { get; set; }
    public decimal Remaining { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var invoice = await _invoiceWorkflow.GetSalesInvoiceDetailsAsync(id.Value);
        if (invoice is null)
        {
            return NotFound();
        }

        Invoice = invoice;
        LineItems = invoice.SalesInvoiceItems.ToList();
        Payments = await _invoiceWorkflow.GetSalesPaymentsAsync(id.Value);
        TotalPaid = Payments.Sum(payment => payment.Amount);
        Remaining = Invoice.TotalAmount - TotalPaid;

        Returns = await _invoiceWorkflow.GetSalesReturnsAsync(id.Value);

        return Page();
    }
}
