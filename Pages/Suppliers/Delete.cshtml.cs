using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SystemManagementSystem.Features.Suppliers.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.Suppliers;

public class DeleteModel : PageModel
{
    private readonly ISupplierService _supplierService;

    public DeleteModel(ISupplierService supplierService)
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

    public async Task<IActionResult> OnPostAsync(int id)
    {
        try
        {
            if (!await _supplierService.DeleteAsync(id)) return NotFound();

            TempData["SuccessMessage"] = "Supplier deleted successfully.";
            return RedirectToPage("./Index");
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "Cannot delete this supplier because they are linked to existing records.";
            return RedirectToPage("./Index");
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "An unexpected error occurred while attempting to delete the supplier.";
            return RedirectToPage("./Index");
        }
    }
}
