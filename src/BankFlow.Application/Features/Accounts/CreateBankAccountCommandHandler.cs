using BankFlow.Application.Abstractions;
using BankFlow.Application.Contracts.Accounts;
using BankFlow.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BankFlow.Application.Features.Accounts;

public sealed class CreateBankAccountCommandHandler : IRequestHandler<CreateBankAccountCommand, BankAccountResponse>
{
    private readonly IBankFlowDbContext _dbContext;

    public CreateBankAccountCommandHandler(IBankFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<BankAccountResponse> Handle(CreateBankAccountCommand request, CancellationToken cancellationToken)
    {
        var customerExists = await _dbContext.Customers
            .AnyAsync(c => c.Id == request.CustomerId, cancellationToken);

        if (!customerExists)
        {
            throw new InvalidOperationException("Customer was not found.");
        }

        if (request.InitialDeposit < 0)
        {
            throw new InvalidOperationException("Initial deposit cannot be negative.");
        }

        var account = new BankAccount
        {
            CustomerId = request.CustomerId,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            Balance = request.InitialDeposit,
            AccountNumber = BuildAccountNumber()
        };

        _dbContext.Accounts.Add(account);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new BankAccountResponse(
            account.Id,
            account.CustomerId,
            account.AccountNumber,
            account.Currency,
            account.Balance,
            account.Status.ToString(),
            account.CreatedUtc);
    }

    private static string BuildAccountNumber()
    {
        return $"BF{DateTime.UtcNow:yyMMdd}{Random.Shared.Next(100000, 999999)}";
    }
}
