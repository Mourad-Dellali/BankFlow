using BankFlow.Application.Contracts.Auth;
using MediatR;

namespace BankFlow.Application.Features.Auth;

public sealed record LoginCommand(string Username, string Password) : IRequest<LoginResponse?>;
