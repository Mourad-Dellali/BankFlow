namespace BankFlow.Application.Contracts.Accounts;

public sealed record AccountTransactionResponse(
    Guid LedgerEntryId,
    Guid TransferId,
    Guid AccountId,
    decimal AmountSigned,
    string Currency,
    DateTime CreatedUtc);