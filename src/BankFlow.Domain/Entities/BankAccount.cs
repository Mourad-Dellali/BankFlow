using BankFlow.Domain.Enums;

namespace BankFlow.Domain.Entities;

public sealed class BankAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public decimal Balance { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public void EnsureCanDebit(decimal amount)
    {
        if (Status != AccountStatus.Active)
        {
            throw new InvalidOperationException("Source account is not active.");
        }

        if (amount <= 0)
        {
            throw new InvalidOperationException("Transfer amount must be positive.");
        }

        if (Balance < amount)
        {
            throw new InvalidOperationException("Insufficient funds.");
        }
    }

    public void Debit(decimal amount)
    {
        EnsureCanDebit(amount);
        Balance -= amount;
    }

    public void Credit(decimal amount)
    {
        if (Status != AccountStatus.Active)
        {
            throw new InvalidOperationException("Destination account is not active.");
        }

        if (amount <= 0)
        {
            throw new InvalidOperationException("Transfer amount must be positive.");
        }

        Balance += amount;
    }
}
