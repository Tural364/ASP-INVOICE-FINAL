using System.Reflection;
using Microsoft.OpenApi.Models;

namespace InvoiceManager.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerServices(
        this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = "Invoice Manager API",
                Description = "API for managing customers, invoices and invoice rows.",
                Contact = new OpenApiContact
                {
                    Name = "Invoice Manager Team",
                    Email = "support@invoicemanager.com"
                },
                License = new OpenApiLicense
                {
                    Name = "MIT License",
                    Url = new Uri("https://opensource.org/license/mit")
                }
            });

            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath, true);
            }
        });

        return services;
    }

    public static void UseSwaggerServices(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Invoice Manager API v1");
                c.RoutePrefix = string.Empty;
                c.DisplayRequestDuration();
                c.EnableFilter();
            });
        }
    }
}