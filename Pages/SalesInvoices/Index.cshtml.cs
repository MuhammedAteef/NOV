using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SystemManagementSystem.Features.Customers.Interface;
using SystemManagementSystem.Features.Invoices.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.SalesInvoices;

public class IndexModel : PageModel
{
    private readonly ICustomerService _customerService;
    private readonly IInvoiceWorkflowService _invoiceWorkflow;
    public List<SalesInvoice> allSalesInvoices = new List<SalesInvoice>();

    public SelectList CustomerList { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CustomerId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? InvoiceId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? SelectedDate { get; set; }

    public IndexModel(ICustomerService customerService, IInvoiceWorkflowService invoiceWorkflow)
    {
        _customerService = customerService;
        _invoiceWorkflow = invoiceWorkflow;
    }

    public async Task OnGetAsync()
    {
        var customers = await _customerService.GetAllWithUserAsync();
        var customerOptions = customers.Select(customer => new
        {
            customer.CustomerId,
            Name = customer.User?.UserName ?? $"Customer #{customer.CustomerId}"
        });
        CustomerList = new SelectList(customerOptions, "CustomerId", "Name", CustomerId);

        var invoices = await _invoiceWorkflow.GetSalesInvoicesAsync();

        if (CustomerId.HasValue && CustomerId.Value > 0)
        {
            invoices = invoices.Where(i => i.CustomerId == CustomerId.Value).ToList();
        }

        if (InvoiceId.HasValue && InvoiceId.Value > 0)
        {
            invoices = invoices.Where(i => i.SalesInvoiceId == InvoiceId.Value).ToList();
        }

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            string term = SearchTerm.Trim();
            if (int.TryParse(term, out int parsedId))
            {
                invoices = invoices.Where(i => i.SalesInvoiceId == parsedId ||
                                              (i.Customer != null && i.Customer.User.UserName.Contains(term, StringComparison.OrdinalIgnoreCase))).ToList();
            }
            else
            {
                invoices = invoices.Where(i => i.Customer != null && i.Customer.User.UserName.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }

        if (!string.IsNullOrWhiteSpace(Status))
        {
            if (Status.Equals("Completed", StringComparison.OrdinalIgnoreCase) || Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                invoices = invoices.Where(i => !i.IsDeleted).ToList();
            }
            else if (Status.Equals("Deleted", StringComparison.OrdinalIgnoreCase))
            {
                invoices = invoices.Where(i => i.IsDeleted).ToList();
            }
        }

        if (SelectedDate.HasValue)
        {
            invoices = invoices.Where(i => i.InvoiceDate.Date == SelectedDate.Value.Date).ToList();
        }

        allSalesInvoices = invoices;
    }
}
