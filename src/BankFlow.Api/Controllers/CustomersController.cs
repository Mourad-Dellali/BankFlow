using Asp.Versioning;
using BankFlow.Api.Contracts.Customers;
using BankFlow.Application.Features.Customers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankFlow.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customers")]
[Authorize(Policy = "CanCreateCustomer")]
public sealed class CustomersController : ControllerBase
{
    private readonly ISender _sender;

    public CustomersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CreateCustomerCommand(request.FullName, request.NationalId), cancellationToken);
        return Created($"/api/v1/customers/{result.Id}", result);
    }
}
