namespace BankFlow.Domain.Entities;

public sealed class LedgerEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TransferId { get; set; }
    public Guid AccountId { get; set; }
    public decimal AmountSigned { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
