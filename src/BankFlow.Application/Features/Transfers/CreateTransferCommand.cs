using BankFlow.Application.Contracts.Transfers;
using MediatR;

namespace BankFlow.Application.Features.Transfers;

public sealed record CreateTransferCommand(
    Guid SourceAccountId,
    Guid DestinationAccountId,
    decimal Amount,
    string Currency,
    string Reference,
    string InitiatedBy,
    string? IdempotencyKey) : IRequest<TransferResponse>;
