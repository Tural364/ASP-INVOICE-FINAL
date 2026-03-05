using InvoiceManager.Common;
using InvoiceManager.DTO.CustomerDTO;
using InvoiceManager.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceManager.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CustomerDto>>>> GetAll()
    {
        var customers = await _customerService.GetAllCustomersAsync();

        return Ok(
            ApiResponse<IEnumerable<CustomerDto>>
                .SuccessResponse(customers, "Customers retrieved successfully")
        );
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> GetById(int id)
    {
        var customer = await _customerService.GetCustomerByIdAsync(id);

        if (customer is null)
            return NotFound(
                ApiResponse<CustomerDto>
                    .ErrorResponse($"Customer with ID {id} not found")
            );

        return Ok(
            ApiResponse<CustomerDto>
                .SuccessResponse(customer, "Customer found")
        );
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> Create(
        [FromBody] CreateCustomerDTO createRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(
                ApiResponse<CustomerDto>
                    .ErrorResponse("Invalid request data")
            );

        var createdCustomer = await _customerService.CreateCustomerAsync(createRequest);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdCustomer.Id },
            ApiResponse<CustomerDto>
                .SuccessResponse(createdCustomer, "Customer created successfully")
        );
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> Update(
        int id,
        [FromBody] UpdateCustomerDto updateRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(
                ApiResponse<CustomerDto>
                    .ErrorResponse("Invalid request data")
            );

        var updatedCustomer = await _customerService.UpdateCustomerAsync(id, updateRequest);

        if (updatedCustomer is null)
            return NotFound(
                ApiResponse<CustomerDto>
                    .ErrorResponse($"Customer with ID {id} not found")
            );

        return Ok(
            ApiResponse<CustomerDto>
                .SuccessResponse(updatedCustomer, "Customer updated successfully")
        );
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var isDeleted = await _customerService.DeleteCustomerAsync(id);

        if (!isDeleted)
            return NotFound(
                ApiResponse<object>
                    .ErrorResponse($"Customer with ID {id} not found")
            );

        return Ok(
            ApiResponse<object>
                .SuccessResponse(null!, "Customer deleted successfully")
        );
    }
}