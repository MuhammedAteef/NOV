using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Features.Suppliers.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.Suppliers;

public class CreateModel : PageModel
{
    private readonly ISupplierService _supplierService;

    public CreateModel(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [BindProperty]
    public Supplier Supplier { get; set; } = default!;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _supplierService.AddAsync(Supplier);
        return RedirectToPage("./Index");
    }
}
