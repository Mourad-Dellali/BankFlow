using BankFlow.Application.Abstractions;
using BankFlow.Domain.Entities;

namespace BankFlow.Infrastructure.Security;

public sealed class AuditLogService : IAuditLogService
{
    private readonly IBankFlowDbContext _dbContext;

    public AuditLogService(IBankFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task LogAsync(
        string action,
        string method,
        string path,
        string username,
        int statusCode,
        string? details,
        CancellationToken cancellationToken)
    {
        _dbContext.AuditLogs.Add(new AuditLog
        {
            Action = action,
            Method = method,
            Path = path,
            Username = username,
            StatusCode = statusCode,
            Details = details,
            CreatedUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
