using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Dashboard;

public sealed record DashboardSummary(
    decimal RevenueToday,
    int TotalProducts,
    int TotalCustomers,
    int TotalSalesInvoices,
    int LowStockCount,
    List<SalesInvoice> RecentSales,
    List<Product> LowStockProducts);
