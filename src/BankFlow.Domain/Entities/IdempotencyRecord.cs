namespace BankFlow.Domain.Entities;

public sealed class IdempotencyRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Endpoint { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public Guid ResourceId { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}