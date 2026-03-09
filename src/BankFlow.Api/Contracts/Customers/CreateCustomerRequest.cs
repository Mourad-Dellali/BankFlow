namespace BankFlow.Api.Contracts.Customers;

public sealed record CreateCustomerRequest(string FullName, string NationalId);
