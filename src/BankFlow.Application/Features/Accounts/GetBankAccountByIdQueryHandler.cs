using BankFlow.Application.Abstractions;
using BankFlow.Application.Contracts.Accounts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BankFlow.Application.Features.Accounts;

public sealed class GetBankAccountByIdQueryHandler : IRequestHandler<GetBankAccountByIdQuery, BankAccountResponse?>
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(30);

    private readonly IBankFlowDbContext _dbContext;
    private readonly IResponseCacheService _cacheService;

    public GetBankAccountByIdQueryHandler(IBankFlowDbContext dbContext, IResponseCacheService cacheService)
    {
        _dbContext = dbContext;
        _cacheService = cacheService;
    }

    public async Task<BankAccountResponse?> Handle(GetBankAccountByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"bankflow:accounts:{request.AccountId}";
        var cached = await _cacheService.GetAsync<BankAccountResponse>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var account = await _dbContext.Accounts
            .AsNoTracking()
            .SingleOrDefaultAsync(a => a.Id == request.AccountId, cancellationToken);

        if (account is null)
        {
            return null;
        }

        var response = new BankAccountResponse(
                account.Id,
                account.CustomerId,
                account.AccountNumber,
                account.Currency,
                account.Balance,
                account.Status.ToString(),
                account.CreatedUtc);

        await _cacheService.SetAsync(cacheKey, response, CacheTtl, cancellationToken);
        return response;
    }
}