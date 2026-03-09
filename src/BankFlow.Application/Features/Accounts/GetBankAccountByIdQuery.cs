using BankFlow.Application.Contracts.Accounts;
using MediatR;

namespace BankFlow.Application.Features.Accounts;

public sealed record GetBankAccountByIdQuery(Guid AccountId) : IRequest<BankAccountResponse?>;