using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Features.Customers.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.Customers;

public class CreateModel : PageModel
{
    private readonly ICustomerService _customerService;

    public CreateModel(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [BindProperty]
    public Customer Customer { get; set; } = default!;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _customerService.AddAsync(Customer);
        TempData["SuccessMessage"] = "Customer created successfully.";

        return RedirectToPage("./Index");
    }
}
