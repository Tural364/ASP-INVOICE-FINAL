using InvoiceManager.DTO.ReportDTO;
using InvoiceManager.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceManager.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpPost("customers")]
    public async Task<IActionResult> GetCustomerReport([FromBody] ReportFilterDto filter)
    {
        var report = await _reportService.GetCustomerReportAsync(filter.StartDate, filter.EndDate);

        return Ok(report);
    }

    [HttpPost("services")]
    public async Task<IActionResult> GetServiceReport([FromBody] ReportFilterDto filter)
    {
        var report = await _reportService.GetServiceReportAsync(filter.StartDate, filter.EndDate);

        return Ok(report);
    }

    [HttpPost("invoices/status")]
    public async Task<IActionResult> GetInvoiceStatusReport([FromBody] ReportFilterDto filter)
    {
        var report = await _reportService.GetInvoiceStatusReportAsync(filter.StartDate, filter.EndDate);

        return Ok(report);
    }
}