namespace BankFlow.Application.Contracts.Accounts;

public sealed record BankAccountResponse(
    Guid Id,
    Guid CustomerId,
    string AccountNumber,
    string Currency,
    decimal Balance,
    string Status,
    DateTime CreatedUtc);
