using BankFlow.Application.Abstractions;
using BankFlow.Application.Contracts.Transfers;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BankFlow.Application.Features.Transfers;

public sealed class GetTransferByIdQueryHandler : IRequestHandler<GetTransferByIdQuery, TransferResponse?>
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);

    private readonly IBankFlowDbContext _dbContext;
    private readonly IResponseCacheService _cacheService;

    public GetTransferByIdQueryHandler(IBankFlowDbContext dbContext, IResponseCacheService cacheService)
    {
        _dbContext = dbContext;
        _cacheService = cacheService;
    }

    public async Task<TransferResponse?> Handle(GetTransferByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"bankflow:transfers:{request.TransferId}";
        var cached = await _cacheService.GetAsync<TransferResponse>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var transfer = await _dbContext.Transfers
            .AsNoTracking()
            .SingleOrDefaultAsync(t => t.Id == request.TransferId, cancellationToken);

        if (transfer is null)
        {
            return null;
        }

        var response = new TransferResponse(
                transfer.Id,
                transfer.SourceAccountId,
                transfer.DestinationAccountId,
                transfer.Amount,
                transfer.Currency,
                transfer.Reference,
                transfer.Status.ToString(),
                transfer.CreatedUtc,
                transfer.CompletedUtc);

        await _cacheService.SetAsync(cacheKey, response, CacheTtl, cancellationToken);
        return response;
    }
}