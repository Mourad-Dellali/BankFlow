namespace BankFlow.Application.Contracts.Audit;

public sealed record AuditLogResponse(
    Guid Id,
    string Action,
    string Method,
    string Path,
    string Username,
    int StatusCode,
    string? Details,
    DateTime CreatedUtc);