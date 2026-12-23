using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Features.Dashboard.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Pages;

public class DashboardModel : PageModel
{
    private readonly IDashboardService _dashboardService;

    public DashboardModel(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public decimal RevenueToday { get; set; }
    public int TotalProducts { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalSalesInvoices { get; set; }
    public int LowStockCount { get; set; }
    public string GreetingMessage { get; set; } = "Welcome back";

    public List<SalesInvoice> RecentSales { get; set; } = new();
    public List<Product> LowStockProducts { get; set; } = new();

    public async Task OnGetAsync()
    {
        var hour = DateTime.Now.Hour;
        if (hour < 12) GreetingMessage = "Good Morning";
        else if (hour < 18) GreetingMessage = "Good Afternoon";
        else GreetingMessage = "Good Evening";

        var summary = await _dashboardService.GetSummaryAsync(DateTime.Today);
        RevenueToday = summary.RevenueToday;
        TotalProducts = summary.TotalProducts;
        TotalCustomers = summary.TotalCustomers;
        TotalSalesInvoices = summary.TotalSalesInvoices;
        LowStockCount = summary.LowStockCount;
        RecentSales = summary.RecentSales;
        LowStockProducts = summary.LowStockProducts;
    }
}
