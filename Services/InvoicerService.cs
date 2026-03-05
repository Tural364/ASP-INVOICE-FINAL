using InvoiceManager.Data;
using InvoiceManager.DTO.InvoiceDTO;
using InvoiceManager.Models;
using InvoiceManager.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace InvoiceManager.Services;

public class InvoicerService : IInvoicerService
{
    private readonly InvoiceDbContext _context;
    private readonly IMapper _mapper;

    public InvoicerService(InvoiceDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<InvoiceDto> CreateInvoiceAsync(CreatedInvoiceDto dto)
    {
        var invoice = _mapper.Map<Invoice>(dto);

        foreach (var row in invoice.Rows)
            row.Sum = row.Quantity * row.Rate;

        invoice.TotalSum = invoice.Rows.Sum(r => r.Sum);
        invoice.Status = Invoice.InvoiceStatus.Created;
        invoice.CreatedAt = DateTimeOffset.UtcNow;

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();
        return _mapper.Map<InvoiceDto>(invoice);
    }

    public async Task<InvoiceDto?> UpdateInvoiceAsync(int id, UpdateInvoiceDto dto)
    {
        var invoice = await _context.Invoices
            .Include(x => x.Rows)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (invoice == null)
            return null;

        if (invoice.Status != Invoice.InvoiceStatus.Created)
            throw new Exception("Only not sent invoices can be edited");

        invoice.StartDate = dto.StartDate;
        invoice.EndDate = dto.EndDate;
        invoice.Comment = dto.Comment;
        invoice.Status = dto.Status;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;

        _context.InvoicesRows.RemoveRange(invoice.Rows);

        invoice.Rows = dto.Rows.Select(x => new InvoiceRow
        {
            Service = x.Service,
            Quantity = x.Quantity,
            Rate = x.Rate,
            Sum = x.Quantity * x.Rate
        }).ToList();

        invoice.TotalSum = invoice.Rows.Sum(x => x.Sum);

        await _context.SaveChangesAsync();

        return new InvoiceDto
        {
            Id = invoice.Id,
            CustomerId = invoice.CustomerId,
            StartDate = invoice.StartDate,
            EndDate = invoice.EndDate,
            Comment = invoice.Comment,
            Status = invoice.Status,
            TotalSum = invoice.TotalSum,
            Rows = invoice.Rows
        };
    }

    public async Task<bool> DeleteInvoiceAsync(int id)
    {
        var invoice = await _context
                            .Invoices
                            .FindAsync(id);

        if (invoice is null)
            return false;

        
        if (invoice.Status != Invoice.InvoiceStatus.Created)
            return false;

        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ArchiveInvoiceAsync(int id)
    {
        var invoice = await _context
                            .Invoices
                            .FindAsync(id);

        if (invoice is null)
            return false;

        invoice.DeletedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangeStatusAsync(int id, Invoice.InvoiceStatus status)
    {
        var invoice = await _context    
                            .Invoices
                            .FindAsync(id);

        if (invoice is null)
            return false;

        invoice.Status = status;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<InvoiceDto>> GetAllInvoicesAsync()
    {
        var invoices = await _context
                            .Invoices   
                            .ToListAsync();

        return _mapper.Map<List<InvoiceDto>>(invoices);
    }

    public async Task<InvoiceDto?> GetInvoiceByIdAsync(int id)
    {
        var invoice = await _context
                            .Invoices
                            .FindAsync(id);

        return _mapper.Map<InvoiceDto?>(invoice);
    }
}