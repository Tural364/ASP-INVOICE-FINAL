using InvoiceManager.Services;
using InvoiceManager.Services.Interfaces;

namespace InvoiceManager.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IInvoicerService, InvoicerService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<InvoicePdfService>();
        services.AddScoped<IReportService, ReportService>();

        return services;
    }
}