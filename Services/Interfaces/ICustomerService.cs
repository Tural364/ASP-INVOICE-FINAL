using InvoiceManager.Controllers;
using InvoiceManager.DTO.CustomerDTO;

namespace InvoiceManager.Services.Interfaces;

public interface ICustomerService
{
    Task<CustomerDto> CreateCustomerAsync(CreateCustomerDTO dto);
    Task<CustomerDto?> UpdateCustomerAsync(int id, UpdateCustomerDto dto);
    Task<bool> DeleteCustomerAsync(int id);
    Task<bool> ArchiveCustomerAsync(int id);
    Task<List<CustomerDto>> GetAllCustomersAsync();
    Task<CustomerDto?> GetCustomerByIdAsync(int id);
}
