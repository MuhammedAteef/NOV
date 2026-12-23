using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Inventory.Interface;

public interface IInventoryService
{
    Task<List<StockHistory>> GetStockHistoryAsync();
}
