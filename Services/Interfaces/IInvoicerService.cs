using InvoiceManager.DTO.InvoiceDTO;
using InvoiceManager.Models;

namespace InvoiceManager.Services.Interfaces;

public interface IInvoicerService
{
    Task<InvoiceDto> CreateInvoiceAsync(CreatedInvoiceDto dto);
    Task<InvoiceDto?> UpdateInvoiceAsync(int id, UpdateInvoiceDto dto);
    Task<bool> ChangeStatusAsync(int id, Invoice.InvoiceStatus status);
    Task<bool> DeleteInvoiceAsync(int id);
    Task<bool> ArchiveInvoiceAsync(int id);
    Task<List<InvoiceDto>> GetAllInvoicesAsync();
    Task<InvoiceDto?> GetInvoiceByIdAsync(int id);
}
