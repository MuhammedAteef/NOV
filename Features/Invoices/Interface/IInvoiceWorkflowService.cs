using SystemManagementSystem.DTO;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Invoices.Interface;

public interface IInvoiceWorkflowService
{
    Task<SalesInvoice?> GetSalesInvoiceByIdAsync(int id);
    Task<List<SalesInvoice>> GetSalesInvoicesAsync();
    Task<SalesInvoice?> GetSalesInvoiceDetailsAsync(int id);
    Task<List<Payment>> GetSalesPaymentsAsync(int invoiceId);
    Task<List<SalesReturn>> GetSalesReturnsAsync(int invoiceId);
    Task<Dictionary<int, int>> GetReturnedSalesQuantitiesAsync(IReadOnlyCollection<int> invoiceItemIds);
    Task<decimal> CalculateSalesInvoiceTotalAsync(IReadOnlyCollection<InvoiceLineItemDTO> lineItems);

    Task<PurchaseInvoice?> GetPurchaseInvoiceByIdAsync(int id);
    Task<List<PurchaseInvoice>> GetPurchaseInvoicesAsync();
    Task<PurchaseInvoice?> GetPurchaseInvoiceDetailsAsync(int id);
    Task<List<Payment>> GetPurchasePaymentsAsync(int invoiceId);
    Task<List<PurchaseRefund>> GetPurchaseRefundsAsync(int invoiceId);
    Task<Dictionary<int, int>> GetRefundedPurchaseQuantitiesAsync(IReadOnlyCollection<int> invoiceItemIds);

    Task<SalesInvoice> CreateSalesInvoiceAsync(
        int customerId,
        DateTime invoiceDate,
        IReadOnlyCollection<InvoiceLineItemDTO> lineItems,
        string paymentMethod,
        string requestKey,
        string? stripePaymentIntentId);

    Task<SalesReturn> CreateSalesReturnAsync(
        int invoiceId,
        IReadOnlyCollection<InvoiceLineItemDTO> lineItems,
        string? reason,
        string requestKey);

    Task SoftDeleteSalesInvoiceAsync(int invoiceId);

    Task<PurchaseInvoice> CreatePurchaseInvoiceAsync(
        int supplierId,
        DateTime invoiceDate,
        decimal remainingAmount,
        IReadOnlyCollection<InvoiceLineItemDTO> lineItems,
        string paymentMethod,
        string requestKey,
        string? stripePaymentIntentId);

    Task SoftDeletePurchaseInvoiceAsync(int invoiceId);

    Task<Payment> AddPurchasePaymentAsync(
        int invoiceId,
        decimal amount,
        string paymentMethod,
        string requestKey,
        string? stripePaymentIntentId);

    Task<PurchaseRefund> CreatePurchaseRefundAsync(
        int invoiceId,
        IReadOnlyCollection<InvoiceLineItemDTO> lineItems,
        string? notes,
        string requestKey);
}
