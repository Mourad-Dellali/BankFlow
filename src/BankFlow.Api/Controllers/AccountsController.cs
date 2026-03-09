using Asp.Versioning;
using BankFlow.Api.Contracts.Accounts;
using BankFlow.Application.Features.Accounts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankFlow.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/accounts")]
[Authorize]
public sealed class AccountsController : ControllerBase
{
    private readonly ISender _sender;

    public AccountsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [Authorize(Policy = "CanCreateAccount")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateBankAccountRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateBankAccountCommand(request.CustomerId, request.Currency, request.InitialDeposit),
            cancellationToken);

        return Created($"/api/v1/accounts/{result.Id}", result);
    }

    [HttpGet("{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid accountId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetBankAccountByIdQuery(accountId), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{accountId:guid}/transactions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTransactions(
        [FromRoute] Guid accountId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var account = await _sender.Send(new GetBankAccountByIdQuery(accountId), cancellationToken);
        if (account is null)
        {
            return NotFound();
        }

        var transactions = await _sender.Send(new GetAccountTransactionsQuery(accountId, page, pageSize), cancellationToken);
        return Ok(transactions);
    }
}
