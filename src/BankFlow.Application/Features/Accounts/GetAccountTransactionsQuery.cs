using BankFlow.Application.Contracts.Accounts;
using MediatR;

namespace BankFlow.Application.Features.Accounts;

public sealed record GetAccountTransactionsQuery(Guid AccountId, int Page, int PageSize)
    : IRequest<IReadOnlyList<AccountTransactionResponse>>;