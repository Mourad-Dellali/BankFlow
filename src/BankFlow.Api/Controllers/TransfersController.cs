using System.Security.Claims;
using Asp.Versioning;
using BankFlow.Api.Contracts.Transfers;
using BankFlow.Application.Features.Transfers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankFlow.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/transfers")]
[Authorize]
public sealed class TransfersController : ControllerBase
{
    private readonly ISender _sender;

    public TransfersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [Authorize(Policy = "CanCreateTransfer")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateTransferRequest request, CancellationToken cancellationToken)
    {
        var initiatedBy = User.FindFirstValue(ClaimTypes.Name) ?? "unknown";

        var result = await _sender.Send(
            new CreateTransferCommand(
                request.SourceAccountId,
                request.DestinationAccountId,
                request.Amount,
                request.Currency,
                request.Reference,
                initiatedBy,
                Request.Headers["Idempotency-Key"].ToString()),
            cancellationToken);

        return Created($"/api/v1/transfers/{result.Id}", result);
    }

    [HttpGet("{transferId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid transferId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetTransferByIdQuery(transferId), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}
