using BankFlow.Application.Abstractions;
using BankFlow.Application.Contracts.Accounts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BankFlow.Application.Features.Accounts;

public sealed class GetAccountTransactionsQueryHandler
    : IRequestHandler<GetAccountTransactionsQuery, IReadOnlyList<AccountTransactionResponse>>
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(30);

    private readonly IBankFlowDbContext _dbContext;
    private readonly IResponseCacheService _cacheService;

    public GetAccountTransactionsQueryHandler(IBankFlowDbContext dbContext, IResponseCacheService cacheService)
    {
        _dbContext = dbContext;
        _cacheService = cacheService;
    }

    public async Task<IReadOnlyList<AccountTransactionResponse>> Handle(
        GetAccountTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? 20 : Math.Min(request.PageSize, 200);
        var skip = (page - 1) * pageSize;
        var cacheKey = $"bankflow:accounts:{request.AccountId}:transactions:{page}:{pageSize}";

        var cached = await _cacheService.GetAsync<List<AccountTransactionResponse>>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var transactions = await _dbContext.LedgerEntries
            .AsNoTracking()
            .Where(x => x.AccountId == request.AccountId)
            .OrderByDescending(x => x.CreatedUtc)
            .ThenBy(x => x.Id)
            .Skip(skip)
            .Take(pageSize)
            .Select(x => new AccountTransactionResponse(
                x.Id,
                x.TransferId,
                x.AccountId,
                x.AmountSigned,
                x.Currency,
                x.CreatedUtc))
            .ToListAsync(cancellationToken);

            await _cacheService.SetAsync(cacheKey, transactions, CacheTtl, cancellationToken);
            return transactions;
    }
}