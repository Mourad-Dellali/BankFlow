using BankFlow.Application.Abstractions;
using BankFlow.Application.Contracts.Transfers;
using BankFlow.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace BankFlow.Application.Features.Transfers;

public sealed class CreateTransferCommandHandler : IRequestHandler<CreateTransferCommand, TransferResponse>
{
    private const string TransferEndpointId = "POST:/api/v1/transfers";

    private readonly IBankFlowDbContext _dbContext;

    public CreateTransferCommandHandler(IBankFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TransferResponse> Handle(CreateTransferCommand request, CancellationToken cancellationToken)
    {
        var idempotencyKey = NormalizeIdempotencyKey(request.IdempotencyKey);
        if (idempotencyKey is not null)
        {
            var existingRecord = await _dbContext.IdempotencyRecords
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x => x.Endpoint == TransferEndpointId && x.Key == idempotencyKey,
                    cancellationToken);

            if (existingRecord is not null)
            {
                var existingTransfer = await _dbContext.Transfers
                    .AsNoTracking()
                    .SingleOrDefaultAsync(t => t.Id == existingRecord.ResourceId, cancellationToken);

                if (existingTransfer is null)
                {
                    throw new InvalidOperationException("Idempotency record points to a missing transfer.");
                }

                return ToTransferResponse(existingTransfer);
            }
        }

        if (request.SourceAccountId == request.DestinationAccountId)
        {
            throw new InvalidOperationException("Source and destination accounts must be different.");
        }

        if (request.Amount <= 0)
        {
            throw new InvalidOperationException("Transfer amount must be positive.");
        }

        IDbContextTransaction? transaction = null;
        var providerName = _dbContext.Database.ProviderName;
        var isInMemory = string.Equals(providerName, "Microsoft.EntityFrameworkCore.InMemory", StringComparison.Ordinal);
        if (!isInMemory)
        {
            transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        var accounts = await _dbContext.Accounts
            .Where(a => a.Id == request.SourceAccountId || a.Id == request.DestinationAccountId)
            .ToListAsync(cancellationToken);

        var source = accounts.SingleOrDefault(a => a.Id == request.SourceAccountId);
        var destination = accounts.SingleOrDefault(a => a.Id == request.DestinationAccountId);

        if (source is null || destination is null)
        {
            throw new InvalidOperationException("Source or destination account was not found.");
        }

        var transferCurrency = request.Currency.Trim().ToUpperInvariant();
        if (!string.Equals(source.Currency, transferCurrency, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(destination.Currency, transferCurrency, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Transfer currency must match account currency.");
        }

        source.Debit(request.Amount);
        destination.Credit(request.Amount);

        var transfer = new Transfer
        {
            SourceAccountId = source.Id,
            DestinationAccountId = destination.Id,
            Amount = request.Amount,
            Currency = transferCurrency,
            Reference = request.Reference.Trim(),
            Status = Domain.Enums.TransferStatus.Completed,
            CompletedUtc = DateTime.UtcNow
        };

        _dbContext.Transfers.Add(transfer);

        if (idempotencyKey is not null)
        {
            _dbContext.IdempotencyRecords.Add(new IdempotencyRecord
            {
                Endpoint = TransferEndpointId,
                Key = idempotencyKey,
                ResourceId = transfer.Id
            });
        }

        _dbContext.LedgerEntries.AddRange(
            new LedgerEntry
            {
                TransferId = transfer.Id,
                AccountId = source.Id,
                AmountSigned = -request.Amount,
                Currency = transferCurrency
            },
            new LedgerEntry
            {
                TransferId = transfer.Id,
                AccountId = destination.Id,
                AmountSigned = request.Amount,
                Currency = transferCurrency
            });

        _dbContext.AuditLogs.Add(new AuditLog
        {
            Action = "TransferCreated",
            Method = "POST",
            Path = "/api/v1/transfers",
            Username = request.InitiatedBy,
            StatusCode = 201,
            Details = $"Transfer {transfer.Id} amount {request.Amount} {transferCurrency}"
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
            await transaction.DisposeAsync();
        }

        return ToTransferResponse(transfer);
    }

    private static string? NormalizeIdempotencyKey(string? idempotencyKey)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return null;
        }

        return idempotencyKey.Trim();
    }

    private static TransferResponse ToTransferResponse(Transfer transfer)
    {
        return new TransferResponse(
            transfer.Id,
            transfer.SourceAccountId,
            transfer.DestinationAccountId,
            transfer.Amount,
            transfer.Currency,
            transfer.Reference,
            transfer.Status.ToString(),
            transfer.CreatedUtc,
            transfer.CompletedUtc);
    }
}
