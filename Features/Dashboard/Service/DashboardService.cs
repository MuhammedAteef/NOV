using Microsoft.EntityFrameworkCore;
using SystemManagementSystem.Features.Dashboard;
using SystemManagementSystem.Features.Dashboard.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Dashboard.Service;

public sealed class DashboardService : IDashboardService
{
    private readonly SalesManagementSystemContext _context;

    public DashboardService(SalesManagementSystemContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummary> GetSummaryAsync(DateTime today)
    {
        var totalProducts = await _context.Products.CountAsync();
        var lowStockProducts = await _context.Products
            .Where(product => product.StockQuantity < 10)
            .OrderBy(product => product.StockQuantity)
            .Take(5)
            .ToListAsync();
        var lowStockCount = await _context.Products.CountAsync(product => product.StockQuantity < 10);
        var totalCustomers = await _context.Customers.CountAsync();
        var totalSalesInvoices = await _context.SalesInvoices.CountAsync(invoice => !invoice.IsDeleted);
        var paidSalesToday = await _context.Payments
            .Where(payment => payment.Status == "Paid" &&
                payment.SalesInvoiceId.HasValue &&
                payment.PaymentDate.Date == today &&
                payment.SalesInvoice != null &&
                !payment.SalesInvoice.IsDeleted)
            .SumAsync(payment => (decimal?)payment.Amount) ?? 0m;
        var activeSalesInvoiceIds = _context.SalesInvoices
            .Where(invoice => !invoice.IsDeleted)
            .Select(invoice => invoice.SalesInvoiceId);
        var salesRefundsToday = await _context.SalesReturns
            .Where(salesReturn => salesReturn.Status == ReturnStatus.Completed &&
                salesReturn.ReturnDate.Date == today &&
                activeSalesInvoiceIds.Contains(salesReturn.InvoiceId))
            .SumAsync(salesReturn => (decimal?)salesReturn.TotalAmount) ?? 0m;
        var recentSales = await _context.SalesInvoices
            .Where(invoice => !invoice.IsDeleted)
            .Include(invoice => invoice.Customer)
                .ThenInclude(customer => customer.User)
            .OrderByDescending(invoice => invoice.InvoiceDate)
            .Take(5)
            .ToListAsync();

        return new DashboardSummary(
            paidSalesToday - salesRefundsToday,
            totalProducts,
            totalCustomers,
            totalSalesInvoices,
            lowStockCount,
            recentSales,
            lowStockProducts);
    }
}
