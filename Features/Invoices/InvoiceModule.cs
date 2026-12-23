using Microsoft.Extensions.DependencyInjection;
using SystemManagementSystem.Features.Invoices.Interface;
using SystemManagementSystem.Features.Invoices.Service;

namespace SystemManagementSystem.Features.Invoices;

public static class InvoiceModule
{
    public static IServiceCollection AddInvoiceModule(this IServiceCollection services)
    {
        services.AddScoped<IInvoiceWorkflowService, InvoiceWorkflowService>();
        services.AddScoped<IInvoiceItemService, InvoiceItemService>();
        return services;
    }
}
