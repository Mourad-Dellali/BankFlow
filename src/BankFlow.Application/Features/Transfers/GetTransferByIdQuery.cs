using BankFlow.Application.Contracts.Transfers;
using MediatR;

namespace BankFlow.Application.Features.Transfers;

public sealed record GetTransferByIdQuery(Guid TransferId) : IRequest<TransferResponse?>;