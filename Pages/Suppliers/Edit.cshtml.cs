using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Features.Suppliers.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.Suppliers;

public class EditModel : PageModel
{
    private readonly ISupplierService _supplierService;

    public EditModel(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [BindProperty]
    public Supplier Supplier { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();

        var supplier = await _supplierService.GetWithUserAsync(id.Value);
        if (supplier is null) return NotFound();

        Supplier = supplier;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!await _supplierService.UpdateAsync(Supplier))
        {
            return NotFound();
        }

        return RedirectToPage("./Index");
    }
}
