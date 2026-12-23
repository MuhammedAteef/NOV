using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Features.Customers.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.Customers;

public class IndexModel : PageModel
{
    private readonly ICustomerService _customerService;
    public List<Customer> allCustomers = new List<Customer>();

    public Dictionary<int, decimal> CustomerTotals { get; set; } = new();

    public IndexModel(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task OnGetAsync()
    {
        allCustomers = await _customerService.GetAllWithUserAsync();
        CustomerTotals = await _customerService.GetInvoiceTotalsAsync();
    }
}
