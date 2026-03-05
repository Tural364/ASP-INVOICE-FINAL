using InvoiceManager.Models;
using Microsoft.EntityFrameworkCore;

namespace InvoiceManager.Data;

public class InvoiceDbContext : DbContext
{
    public InvoiceDbContext(DbContextOptions options) : base(options)
    {}

    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceRow> InvoicesRows => Set<InvoiceRow>();
}
