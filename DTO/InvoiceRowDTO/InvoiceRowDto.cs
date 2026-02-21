namespace InvoiceManager.DTO.InvoiceRowDTO;

public class InvoiceRowDto
{
    public string Service { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal Sum { get; set; }
}
