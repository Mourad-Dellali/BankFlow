using BankFlow.Application.Contracts.Audit;
using MediatR;

namespace BankFlow.Application.Features.AuditLogs;

public sealed record GetAuditLogsQuery(int Page, int PageSize) : IRequest<IReadOnlyList<AuditLogResponse>>;