using BankFlow.Application.Contracts.Accounts;
using MediatR;

namespace BankFlow.Application.Features.Accounts;

public sealed record CreateBankAccountCommand(Guid CustomerId, string Currency, decimal InitialDeposit) : IRequest<BankAccountResponse>;
