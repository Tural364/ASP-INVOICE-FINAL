namespace InvoiceManager.Models;

public class Invoice
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public List<InvoiceRow> Rows { get; set; } 
        = new List<InvoiceRow>();
    public decimal TotalSum { get; set; }
    public string? Comment { get; set; } = string.Empty;
    public InvoiceStatus Status { get; set; }  
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    public enum InvoiceStatus
    {
        Created,
        Sent,
        Received,
        Paid,
        Cancelled,
        Rejected
    }
}