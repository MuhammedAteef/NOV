using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SystemManagementSystem.Features.Categories.Interface;
using SystemManagementSystem.Features.Products.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.Products;

public class EditModel : PageModel
{
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public EditModel(ICategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    [BindProperty]
    public Product Product { get; set; } = default!;

    public SelectList CategoryList { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();

        var product = await _productService.GetByIdAsync(id.Value);
        if (product is null) return NotFound();

        Product = product;
        var categories = await _categoryService.GetAllAsync();
        CategoryList = new SelectList(categories, "CategoryId", "Name", Product.CategoryId);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Product.Category");

        if (!ModelState.IsValid)
        {
            var categories = await _categoryService.GetAllAsync();
            CategoryList = new SelectList(categories, "CategoryId", "Name", Product.CategoryId);
            return Page();
        }

        if (!await _productService.UpdateAsync(Product))
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Product updated successfully.";
        return RedirectToPage("./Index");
    }
}
