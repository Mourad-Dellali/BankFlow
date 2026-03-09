namespace BankFlow.Application.Contracts.Customers;

public sealed record CustomerResponse(Guid Id, string FullName, string NationalId, DateTime CreatedUtc);
