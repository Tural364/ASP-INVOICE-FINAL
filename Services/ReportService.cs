using InvoiceManager.Data;
using InvoiceManager.DTO.ReportDTO;
using InvoiceManager.Models;
using InvoiceManager.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvoiceManager.Services;

public class ReportService : IReportService
{
    private readonly InvoiceDbContext _context;

    public ReportService(InvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CustomerReportDto>> GetCustomerReportAsync(DateTimeOffset start, DateTimeOffset end)
    {
        return await _context.Customers
            .Select(c => new CustomerReportDto
            {
                CustomerId = c.Id,
                CustomerName = c.Name,
                InvoiceCount = _context.Invoices.Count(i => i.CustomerId == c.Id && i.CreatedAt >= start && i.CreatedAt <= end),
                TotalSum = _context.Invoices
                    .Where(i => i.CustomerId == c.Id && i.CreatedAt >= start && i.CreatedAt <= end)
                    .Sum(i => (decimal?)i.TotalSum) ?? 0
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<ServiceReportDto>> GetServiceReportAsync(DateTimeOffset start, DateTimeOffset end)
    {
        return await _context.Invoices
            .Where(i => i.CreatedAt >= start && i.CreatedAt <= end)
            .SelectMany(i => i.Rows)
            .GroupBy(r => r.Service)
            .Select(g => new ServiceReportDto
            {
                Service = g.Key,
                InvoiceCount = g.Count(),
                TotalSum = g.Sum(r => r.Sum)
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<InvoiceStatusReportDto>> GetInvoiceStatusReportAsync(DateTimeOffset start, DateTimeOffset end)
    {
        return await _context.Invoices
            .Where(i => i.CreatedAt >= start && i.CreatedAt <= end)
            .GroupBy(i => i.Status)
            .Select(g => new InvoiceStatusReportDto
            {
                Status = g.Key.ToString(),
                Count = g.Count()
            })
            .ToListAsync();
    }
}