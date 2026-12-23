using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SystemManagementSystem.Features.Invoices.Interface;
using SystemManagementSystem.Features.Suppliers.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.PurchaseInvoices;

public class IndexModel : PageModel
{
    private readonly ISupplierService _supplierService;
    private readonly IInvoiceWorkflowService _invoiceWorkflow;
    public List<PurchaseInvoice> allPurchaseInvoices = new List<PurchaseInvoice>();

    public SelectList SupplierList { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? SupplierId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? InvoiceId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }
    [BindProperty(SupportsGet = true)]
    public DateTime? SelectedDate { get; set; }

    public IndexModel(ISupplierService supplierService, IInvoiceWorkflowService invoiceWorkflow)
    {
        _supplierService = supplierService;
        _invoiceWorkflow = invoiceWorkflow;
    }

    public async Task OnGetAsync()
    {
        var suppliers = await _supplierService.GetAllWithUserAsync();
        var supplierOptions = suppliers.Select(supplier => new
        {
            supplier.SupplierId,
            Name = supplier.User?.UserName ?? $"Supplier #{supplier.SupplierId}"
        });
        SupplierList = new SelectList(supplierOptions, "SupplierId", "Name", SupplierId);

        var invoices = await _invoiceWorkflow.GetPurchaseInvoicesAsync();

        if (SupplierId.HasValue && SupplierId.Value > 0)
        {
            invoices = invoices.Where(i => i.SupplierId == SupplierId.Value).ToList();
        }

        if (InvoiceId.HasValue && InvoiceId.Value > 0)
        {
            invoices = invoices.Where(i => i.PurchaseInvoiceId == InvoiceId.Value).ToList();
        }

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            string term = SearchTerm.Trim();
            if (int.TryParse(term, out int parsedId))
            {
                invoices = invoices.Where(i => i.PurchaseInvoiceId == parsedId ||
                                              (i.Supplier != null && i.Supplier.User.UserName.Contains(term, StringComparison.OrdinalIgnoreCase))).ToList();
            }
            else
            {
                invoices = invoices.Where(i => i.Supplier != null && i.Supplier.User.UserName.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }

        if (!string.IsNullOrWhiteSpace(Status))
        {
            if (Status.Equals("Completed", StringComparison.OrdinalIgnoreCase))
            {
                invoices = invoices.Where(i => i.RemainingAmount == 0 && !i.IsDeleted).ToList();
            }
            else if (Status.Equals("UnCompleted", StringComparison.OrdinalIgnoreCase) || Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
            {
                invoices = invoices.Where(i => i.RemainingAmount > 0 && !i.IsDeleted).ToList();
            }
            else if (Status.Equals("Deleted", StringComparison.OrdinalIgnoreCase))
            {
                invoices = invoices.Where(i => i.IsDeleted).ToList();
            }
        }
        if (SelectedDate.HasValue)
        {
            invoices = invoices.Where(i => i.InvoiceDate == SelectedDate.Value).ToList();
        }

        allPurchaseInvoices = invoices;
    }
}
