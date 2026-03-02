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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(user =>
        {
            user.HasKey(u => u.Id);
            user.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(200);
            user.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(256);
            user.Property(u => u.Password)
                .IsRequired();
            user.Property(u => u.Address)
                .HasMaxLength(200);
            user.Property(u => u.PhoneNumber)
                .HasMaxLength(15);
            user.Property(u => u.CreatedAt)
                .IsRequired();
            user.Property(u => u.UpdatedAt)
                .IsRequired();
        });

        modelBuilder.Entity<Customer>(customer =>
        {
            customer.HasKey(c => c.Id);
            customer.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(200);
            customer.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(256);
            customer.Property(c => c.Address)
                .HasMaxLength(100);
            customer.Property(c => c.PhoneNumber)
                .HasMaxLength(15);
            customer.Property(c => c.CreatedAt)
                .IsRequired();
            customer.Property(c => c.UpdatedAt)
                .IsRequired();
        });

        modelBuilder.Entity<Invoice>(invoice =>
        {
            invoice.HasKey(i => i.Id);
            invoice.Property(i => i.Comment)
                .HasMaxLength(500);
            invoice.Property(i => i.TotalSum)
                .HasPrecision(18, 2);
            invoice.Property(i => i.Status)
                .IsRequired();
            invoice.Property(i => i.CreatedAt)
                .IsRequired();

            invoice.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(i => i.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InvoiceRow>(row =>
        {
            row.HasKey(r => r.Id);
            row.Property(r => r.Service)
                .IsRequired()
                .HasMaxLength(200);
            row.Property(r => r.Quantity)
                .HasPrecision(18, 2);
            row.Property(r => r.Rate)
                .HasPrecision(18, 2);
            row.Property(r => r.Sum)
                .HasPrecision(18, 2);

            row.HasOne(r => r.Invoice)         
                .WithMany(i => i.Rows)          
                .HasForeignKey(r => r.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
