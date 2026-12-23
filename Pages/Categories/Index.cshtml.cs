using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Models;
using SystemManagementSystem.Features.Categories.Interface;

namespace SystemManagementSystem.Pages.Categories;

public class IndexModel : PageModel
{
    private readonly ICategoryService _categoryService;
    public List<Category> allCategories = new List<Category>();

    public IndexModel(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task OnGetAsync()
    {
        allCategories = await _categoryService.GetAllAsync();
    }
}
