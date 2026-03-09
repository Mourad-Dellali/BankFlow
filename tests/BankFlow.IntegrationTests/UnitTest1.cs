using BankFlow.Application.Features.Transfers;
using BankFlow.Domain.Entities;
using BankFlow.Domain.Enums;
using BankFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BankFlow.IntegrationTests;

public class UnitTest1
{
    [Fact]
    public async Task CreateTransfer_WithSameIdempotencyKey_ReplaysOriginalResultWithoutDoubleCharging()
    {
        var dbName = $"bankflow-idempotency-{Guid.NewGuid()}";
        var options = new DbContextOptionsBuilder<BankFlowDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        await using var dbContext = new BankFlowDbContext(options);

        var sourceAccount = new BankAccount
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            AccountNumber = "ACC000001",
            Currency = "USD",
            Balance = 100m
        };

        var destinationAccount = new BankAccount
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            AccountNumber = "ACC000002",
            Currency = "USD",
            Balance = 10m
        };

        dbContext.Accounts.AddRange(sourceAccount, destinationAccount);
        await dbContext.SaveChangesAsync();

        var handler = new CreateTransferCommandHandler(dbContext);
        var request = new CreateTransferCommand(
            sourceAccount.Id,
            destinationAccount.Id,
            10m,
            "USD",
            "rent",
            "teller",
            "transfer-123");

        var firstResult = await handler.Handle(request, CancellationToken.None);
        var secondResult = await handler.Handle(request, CancellationToken.None);

        Assert.Equal(firstResult.Id, secondResult.Id);

        var sourceAfter = await dbContext.Accounts.SingleAsync(x => x.Id == sourceAccount.Id);
        var destinationAfter = await dbContext.Accounts.SingleAsync(x => x.Id == destinationAccount.Id);

        Assert.Equal(90m, sourceAfter.Balance);
        Assert.Equal(20m, destinationAfter.Balance);
        Assert.Equal(1, await dbContext.Transfers.CountAsync());
        Assert.Equal(2, await dbContext.LedgerEntries.CountAsync());
        Assert.Equal(1, await dbContext.IdempotencyRecords.CountAsync());
    }

    [Fact]
    public async Task CreateTransfer_WithInsufficientFunds_ThrowsAndDoesNotPersistTransfer()
    {
        await using var dbContext = CreateInMemoryDbContext();
        var (sourceAccount, destinationAccount) = await SeedActiveUsdAccountsAsync(dbContext, 5m, 10m);

        var handler = new CreateTransferCommandHandler(dbContext);
        var request = new CreateTransferCommand(
            sourceAccount.Id,
            destinationAccount.Id,
            10m,
            "USD",
            "rent",
            "teller",
            null);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(request, CancellationToken.None));

        Assert.Equal("Insufficient funds.", exception.Message);
        Assert.Equal(0, await dbContext.Transfers.CountAsync());
        Assert.Equal(0, await dbContext.LedgerEntries.CountAsync());
    }

    [Fact]
    public async Task CreateTransfer_WhenDestinationIsInactive_ThrowsAndDoesNotPersistTransfer()
    {
        await using var dbContext = CreateInMemoryDbContext();
        var sourceAccount = new BankAccount
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            AccountNumber = "ACC100001",
            Currency = "USD",
            Balance = 100m,
            Status = AccountStatus.Active
        };

        var destinationAccount = new BankAccount
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            AccountNumber = "ACC100002",
            Currency = "USD",
            Balance = 10m,
            Status = AccountStatus.Frozen
        };

        dbContext.Accounts.AddRange(sourceAccount, destinationAccount);
        await dbContext.SaveChangesAsync();

        var handler = new CreateTransferCommandHandler(dbContext);
        var request = new CreateTransferCommand(
            sourceAccount.Id,
            destinationAccount.Id,
            10m,
            "USD",
            "rent",
            "teller",
            null);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(request, CancellationToken.None));

        Assert.Equal("Destination account is not active.", exception.Message);
        Assert.Equal(0, await dbContext.Transfers.CountAsync());
    }

    [Fact]
    public async Task CreateTransfer_WhenCurrencyDoesNotMatch_ThrowsAndDoesNotPersistTransfer()
    {
        await using var dbContext = CreateInMemoryDbContext();
        var (sourceAccount, destinationAccount) = await SeedActiveUsdAccountsAsync(dbContext, 100m, 10m);

        var handler = new CreateTransferCommandHandler(dbContext);
        var request = new CreateTransferCommand(
            sourceAccount.Id,
            destinationAccount.Id,
            10m,
            "EUR",
            "rent",
            "teller",
            null);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(request, CancellationToken.None));

        Assert.Equal("Transfer currency must match account currency.", exception.Message);
        Assert.Equal(0, await dbContext.Transfers.CountAsync());
    }

    private static BankFlowDbContext CreateInMemoryDbContext()
    {
        var dbName = $"bankflow-tests-{Guid.NewGuid()}";
        var options = new DbContextOptionsBuilder<BankFlowDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        return new BankFlowDbContext(options);
    }

    private static async Task<(BankAccount sourceAccount, BankAccount destinationAccount)> SeedActiveUsdAccountsAsync(
        BankFlowDbContext dbContext,
        decimal sourceBalance,
        decimal destinationBalance)
    {
        var sourceAccount = new BankAccount
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            AccountNumber = "ACC000001",
            Currency = "USD",
            Balance = sourceBalance,
            Status = AccountStatus.Active
        };

        var destinationAccount = new BankAccount
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            AccountNumber = "ACC000002",
            Currency = "USD",
            Balance = destinationBalance,
            Status = AccountStatus.Active
        };

        dbContext.Accounts.AddRange(sourceAccount, destinationAccount);
        await dbContext.SaveChangesAsync();
        return (sourceAccount, destinationAccount);
    }
}
