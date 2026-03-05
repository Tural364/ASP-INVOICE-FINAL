using FluentValidation;
using FluentValidation.AspNetCore;

namespace InvoiceManager.Extensions;

public static class ValidationExtensions
{
    public static IServiceCollection AddValidationServices(
        this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<Program>();
        services.AddFluentValidationAutoValidation();

        return services;
    }
}