using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Features.Customers.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.Customers;

public class EditModel : PageModel
{
    private readonly ICustomerService _customerService;

    public EditModel(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [BindProperty]
    public Customer Customer { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();

        var customer = await _customerService.GetWithUserAsync(id.Value);
        if (customer is null) return NotFound();

        Customer = customer;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!await _customerService.UpdateAsync(Customer))
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Customer updated successfully.";
        return RedirectToPage("./Index");
    }
}
