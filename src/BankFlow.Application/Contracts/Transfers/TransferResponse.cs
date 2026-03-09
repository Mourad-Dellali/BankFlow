namespace BankFlow.Application.Contracts.Transfers;

public sealed record TransferResponse(
    Guid Id,
    Guid SourceAccountId,
    Guid DestinationAccountId,
    decimal Amount,
    string Currency,
    string Reference,
    string Status,
    DateTime CreatedUtc,
    DateTime? CompletedUtc);
