namespace BankFlow.Application.Contracts.Auth;

public sealed record LoginResponse(string AccessToken, DateTime ExpiresUtc, string Username, string Role);
