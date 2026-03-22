using System.ComponentModel.DataAnnotations;
using CravePlan.Application.DTOs.Customers;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CravePlan.Api.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAll()
    {
        var customers = await _customerService.GetAllAsync();
        return Ok(customers);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CustomerDto>> GetById(Guid id)
    {
        var customer = await _customerService.GetByIdAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        return Ok(customer);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerRequest request)
    {
        var (customer, error) = await _customerService.CreateAsync(request.UserId);
        return error switch
        {
            CreateCustomerError.UserNotFound => BadRequest(new { errors = new[] { "User with the given userId does not exist." } }),
            CreateCustomerError.AlreadyExists => Conflict(new { errors = new[] { "A customer for this user already exists." } }),
            _ when customer is not null => CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer),
            _ => Problem(statusCode: StatusCodes.Status500InternalServerError),
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CustomerDto>> Update(Guid id, [FromBody] UpdateCustomerDto dto)
    {
        var customer = await _customerService.UpdateAsync(id, dto);
        if (customer is null)
        {
            return NotFound();
        }

        return Ok(customer);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _customerService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    public sealed class CreateCustomerRequest
    {
        [Required]
        public string UserId { get; init; } = string.Empty;
    }
}