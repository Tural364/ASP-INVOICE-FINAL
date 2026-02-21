using InvoiceManager.Models;

namespace InvoiceManager.DTO.InvoiceDTO;

public class InvoiceDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string? Comment { get; set; }
    public Invoice.InvoiceStatus Status { get; set; }
    public decimal TotalSum { get; set; }
    public IEnumerable<InvoiceRow> Rows { get; set; } = new List<InvoiceRow>();
}