using InvoiceManager.Common;
using InvoiceManager.Data;
using InvoiceManager.DTO.InvoiceDTO;
using InvoiceManager.Services;
using InvoiceManager.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceManager.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InvoicesController : ControllerBase
{
    private readonly IInvoicerService _invoiceService;

    public InvoicesController(IInvoicerService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<InvoiceDto>>>> GetAll()
    {
        var invoices = await _invoiceService.GetAllInvoicesAsync();
        return Ok(ApiResponse<IEnumerable<InvoiceDto>>.SuccessResponse(invoices, "Invoices retrieved successfully"));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> GetById(int id)
    {
        var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
        if (invoice is null)
            return NotFound(ApiResponse<InvoiceDto>.ErrorResponse($"Invoice with ID {id} not found"));

        return Ok(ApiResponse<InvoiceDto>.SuccessResponse(invoice, "Invoice found"));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> Create([FromBody] CreatedInvoiceDto createDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<InvoiceDto>.ErrorResponse("Invalid request data"));

        var createdInvoice = await _invoiceService.CreateInvoiceAsync(createDto);
        return CreatedAtAction(
            nameof(GetById),
            new { id = createdInvoice.Id },
            ApiResponse<InvoiceDto>.SuccessResponse(createdInvoice, "Invoice created successfully")
        );
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> Update(int id, [FromBody] UpdateInvoiceDto updateDto)
    {
        var result = await _invoiceService.UpdateInvoiceAsync(id, updateDto);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPatch("{id}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> ChangeStatus(int id, [FromBody] UpdateInvoiceDto statusDto)
    {
        var success = await _invoiceService.ChangeStatusAsync(id, statusDto.Status);

        if (!success)
            return NotFound(ApiResponse<object>.ErrorResponse($"Invoice with ID {id} not found"));

        var updatedInvoice = await _invoiceService.GetInvoiceByIdAsync(id);
        return Ok(ApiResponse<InvoiceDto>.SuccessResponse(updatedInvoice!, "Invoice status updated successfully"));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var isDeleted = await _invoiceService.DeleteInvoiceAsync(id);
        if (!isDeleted)
            return NotFound(ApiResponse<object>.ErrorResponse($"Invoice with ID {id} not found or already sent"));

        return Ok(ApiResponse<object>.SuccessResponse(null!, "Invoice deleted successfully"));
    }

    [HttpGet("{id}/download/pdf")]
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var invoice = await _invoiceService.GetInvoiceByIdAsync(id);

        if (invoice == null)
            return NotFound();

        throw new NotImplementedException("Метод генерации PDF не реализован. Необходимо внедрить сервис генерации PDF.");
    }

    [HttpGet("{id}/download/docx")]
    public async Task<IActionResult> DownloadDocx(int id)
    {
        var invoice = await _invoiceService.GetInvoiceByIdAsync(id);

        if (invoice == null) 
            return NotFound();

        throw new NotImplementedException("Метод генерации DOCX не реализован. Необходимо внедрить сервис генерации DOCX.");
    }
}