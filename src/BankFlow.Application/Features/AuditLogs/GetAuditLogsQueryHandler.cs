using BankFlow.Application.Abstractions;
using BankFlow.Application.Contracts.Audit;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BankFlow.Application.Features.AuditLogs;

public sealed class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, IReadOnlyList<AuditLogResponse>>
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(30);

    private readonly IBankFlowDbContext _dbContext;
    private readonly IResponseCacheService _cacheService;

    public GetAuditLogsQueryHandler(IBankFlowDbContext dbContext, IResponseCacheService cacheService)
    {
        _dbContext = dbContext;
        _cacheService = cacheService;
    }

    public async Task<IReadOnlyList<AuditLogResponse>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? 20 : Math.Min(request.PageSize, 200);
        var skip = (page - 1) * pageSize;
        var cacheKey = $"bankflow:audit-logs:{page}:{pageSize}";

        var cached = await _cacheService.GetAsync<List<AuditLogResponse>>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var auditLogs = await _dbContext.AuditLogs
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedUtc)
            .ThenBy(x => x.Id)
            .Skip(skip)
            .Take(pageSize)
            .Select(x => new AuditLogResponse(
                x.Id,
                x.Action,
                x.Method,
                x.Path,
                x.Username,
                x.StatusCode,
                x.Details,
                x.CreatedUtc))
            .ToListAsync(cancellationToken);

            await _cacheService.SetAsync(cacheKey, auditLogs, CacheTtl, cancellationToken);
            return auditLogs;
    }
}