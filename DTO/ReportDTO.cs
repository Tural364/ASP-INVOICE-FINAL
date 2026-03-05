namespace InvoiceManager.DTO.ReportDTO;

public class ReportFilterDto
{
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
}

public class CustomerReportDto
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int InvoiceCount { get; set; }
    public decimal TotalSum { get; set; }
}

public class ServiceReportDto
{
    public string Service { get; set; } = string.Empty;
    public int InvoiceCount { get; set; }
    public decimal TotalSum { get; set; }
}

public class InvoiceStatusReportDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}