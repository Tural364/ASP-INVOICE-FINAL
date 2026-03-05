using InvoiceManager.Data;
using Microsoft.EntityFrameworkCore;

namespace InvoiceManager.Extensions;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnectionString");

        services.AddDbContext<InvoiceDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}