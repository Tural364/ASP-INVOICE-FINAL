using InvoiceManager.Models;

namespace InvoiceManager.DTO.InvoiceDTO;

public class CreatedInvoiceDto
{
    public int CustomerId { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string? Comment { get; set; } = string.Empty;
    public IEnumerable<InvoiceRow> Rows {  get; set; }
        = new List<InvoiceRow>();
}
