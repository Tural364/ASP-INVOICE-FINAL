using InvoiceManager.Models;

namespace InvoiceManager.DTO.InvoiceDTO;

public class UpdateInvoiceDto
{
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string? Comment { get; set; } = string.Empty;
    public Invoice.InvoiceStatus Status { get; set; }
    public IEnumerable<InvoiceRow> Rows { get; set; }
        = new List<InvoiceRow>();
}
