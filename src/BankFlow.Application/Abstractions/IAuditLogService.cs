namespace BankFlow.Application.Abstractions;

public interface IAuditLogService
{
    Task LogAsync(string action, string method, string path, string username, int statusCode, string? details, CancellationToken cancellationToken);
}
