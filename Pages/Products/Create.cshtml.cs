using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SystemManagementSystem.Features.Categories.Interface;
using SystemManagementSystem.Features.Products.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.Products;

public class CreateModel : PageModel
{
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public CreateModel(ICategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    [BindProperty]
    public Product Product { get; set; } = new();

    public SelectList CategoryList { get; set; } = default!;

    public async Task OnGet()
    {
        CategoryList = new SelectList(await _categoryService.GetAllAsync(), "CategoryId", "Name");
    }

    public async Task<IActionResult> OnPost()
    {
        ModelState.Remove("Product.Category");

        if (!ModelState.IsValid)
        {
            CategoryList = new SelectList(await _categoryService.GetAllAsync(), "CategoryId", "Name");
            return Page();
        }

        await _productService.AddAsync(Product);
        TempData["SuccessMessage"] = "Product created successfully.";
        return RedirectToPage("./Index");
    }
}
