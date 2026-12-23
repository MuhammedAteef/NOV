using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Features.Inventory.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages.StockHistory;

public class IndexModel : PageModel
{
    private readonly IInventoryService _inventoryService;
    public List<SystemManagementSystem.Models.StockHistory> allStockHistories = new List<SystemManagementSystem.Models.StockHistory>();

    public IndexModel(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task OnGetAsync()
    {
        allStockHistories = await _inventoryService.GetStockHistoryAsync();
    }
}
