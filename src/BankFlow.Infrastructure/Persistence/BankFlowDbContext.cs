using BankFlow.Application.Abstractions;
using BankFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankFlow.Infrastructure.Persistence;

public sealed class BankFlowDbContext : DbContext, IBankFlowDbContext
{
    public BankFlowDbContext(DbContextOptions<BankFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<BankAccount> Accounts => Set<BankAccount>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(x => x.Username).IsUnique();
            entity.Property(x => x.Username).HasMaxLength(100);
            entity.Property(x => x.PasswordHash).HasMaxLength(1000);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasIndex(x => x.NationalId).IsUnique();
            entity.Property(x => x.FullName).HasMaxLength(200);
            entity.Property(x => x.NationalId).HasMaxLength(30);
        });

        modelBuilder.Entity<BankAccount>(entity =>
        {
            entity.HasIndex(x => x.AccountNumber).IsUnique();
            entity.Property(x => x.AccountNumber).HasMaxLength(40);
            entity.Property(x => x.Currency).HasMaxLength(3);
            entity.Property(x => x.Balance).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Transfer>(entity =>
        {
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.Currency).HasMaxLength(3);
            entity.Property(x => x.Reference).HasMaxLength(300);
        });

        modelBuilder.Entity<LedgerEntry>(entity =>
        {
            entity.Property(x => x.AmountSigned).HasPrecision(18, 2);
            entity.Property(x => x.Currency).HasMaxLength(3);
            entity.HasIndex(x => x.TransferId);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(x => x.Action).HasMaxLength(120);
            entity.Property(x => x.Method).HasMaxLength(20);
            entity.Property(x => x.Path).HasMaxLength(250);
            entity.Property(x => x.Username).HasMaxLength(100);
        });

        modelBuilder.Entity<IdempotencyRecord>(entity =>
        {
            entity.Property(x => x.Endpoint).HasMaxLength(100);
            entity.Property(x => x.Key).HasMaxLength(200);
            entity.HasIndex(x => new { x.Endpoint, x.Key }).IsUnique();
        });

        base.OnModelCreating(modelBuilder);
    }
}
