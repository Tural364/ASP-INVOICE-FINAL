using InvoiceManager.Data;
using InvoiceManager.DTO.CustomerDTO;
using InvoiceManager.Models;
using InvoiceManager.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace InvoiceManager.Services;

public class CustomerService : ICustomerService
{
    private readonly InvoiceDbContext _context;
    private readonly IMapper _mapper;

    public CustomerService(InvoiceDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerDTO dto)
    {
        var customer = _mapper.Map<Customer>(dto);

        customer.CreatedAt = DateTimeOffset.UtcNow;
        customer.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Customers.Add(customer);

        await _context.SaveChangesAsync();

        return _mapper.Map<CustomerDto>(customer);
    }
    public async Task<bool> DeleteCustomerAsync(int id)
    {
        var customer = await _context
                        .Customers
                        .FindAsync(id);
        if (customer is null)
            return false;

        var hasInvoices = await _context
                        .Invoices
                        .AnyAsync(i => i.CustomerId == id);

        if (hasInvoices) 
            return false;

        _context
                .Customers
                .Remove(customer);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<CustomerDto>> GetAllCustomersAsync()
    {
        var customers = await _context
                            .Customers
                            .ToListAsync();

        return _mapper.Map<List<CustomerDto>>(customers);
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(int id)
    {
        var customer = await _context
                        .Customers
                        .FindAsync(id);
        return _mapper.Map<CustomerDto?>(customer);
    }

    public async Task<CustomerDto?> UpdateCustomerAsync(int id, UpdateCustomerDto dto)
    {
        var customer = await _context   
                            .Customers
                            .FindAsync(id);

        if (customer is null)
            return null;

        _mapper.Map(dto, customer);
        customer.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
        return _mapper.Map<CustomerDto>(customer);
    }

    public async Task<bool> ArchiveCustomerAsync(int id)
    {
        var customer = await _context
                            .Customers
                            .FindAsync(id);

        if (customer is null)
            return false;

        customer.DeletedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
}