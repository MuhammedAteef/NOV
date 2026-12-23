using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Features.Suppliers.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.Suppliers;

public class IndexModel : PageModel
{
    private readonly ISupplierService _supplierService;
    public List<Supplier> allSuppliers = new List<Supplier>();

    public IndexModel(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    public async Task OnGetAsync()
    {
        allSuppliers = await _supplierService.GetAllWithUserAsync();
    }
}
