using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Features.Products.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.Products;

public class IndexModel : PageModel
{
    private readonly IProductService _productService;
    public List<Product> allProducts = new List<Product>();

    public IndexModel(IProductService productService)
    {
        _productService = productService;
    }

    public async Task OnGetAsync()
    {
        allProducts = await _productService.GetAllWithCategoryAsync();
    }
}
