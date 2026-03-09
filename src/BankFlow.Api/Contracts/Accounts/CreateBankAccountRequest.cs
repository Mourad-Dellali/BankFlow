namespace BankFlow.Api.Contracts.Accounts;

public sealed record CreateBankAccountRequest(Guid CustomerId, string Currency, decimal InitialDeposit);
