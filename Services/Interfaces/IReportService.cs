using InvoiceManager.DTO.ReportDTO;

namespace InvoiceManager.Services.Interfaces;

public interface IReportService
{
    Task<IEnumerable<CustomerReportDto>> GetCustomerReportAsync(DateTimeOffset start, DateTimeOffset end);
    Task<IEnumerable<ServiceReportDto>> GetServiceReportAsync(DateTimeOffset start, DateTimeOffset end);
    Task<IEnumerable<InvoiceStatusReportDto>> GetInvoiceStatusReportAsync(DateTimeOffset start, DateTimeOffset end);
}