using Microsoft.EntityFrameworkCore;
using SystemManagementSystem.Features.Inventory.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Inventory.Service;

public sealed class InventoryService : IInventoryService
{
    private readonly SalesManagementSystemContext _context;

    public InventoryService(SalesManagementSystemContext context)
    {
        _context = context;
    }

    public Task<List<StockHistory>> GetStockHistoryAsync()
    {
        return _context.StockHistories
            .Include(history => history.Product)
            .ToListAsync();
    }
}
