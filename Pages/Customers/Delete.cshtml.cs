using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SystemManagementSystem.Features.Customers.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.Customers;

public class DeleteModel : PageModel
{
    private readonly ICustomerService _customerService;

    public DeleteModel(ICustomerService customerService)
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

    public async Task<IActionResult> OnPostAsync(int id)
    {
        try
        {
            if (!await _customerService.DeleteAsync(id)) return NotFound();

            TempData["SuccessMessage"] = "Customer deleted successfully.";
            return RedirectToPage("./Index");
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "Cannot delete this customer because they are linked to existing sales invoices.";
            return RedirectToPage("./Index");
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "An unexpected error occurred while attempting to delete the customer.";
            return RedirectToPage("./Index");
        }
    }
}
