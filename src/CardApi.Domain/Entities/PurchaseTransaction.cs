using CardApi.Domain.ValueObjects;

namespace CardApi.Domain.Entities;

public sealed class PurchaseTransaction
{
    public Guid Id { get; set; }

    public Guid CardId { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateOnly TransactionDate { get; set; }

    public Money Amount { get; set; } = Money.Zero("USD");

    public Card? Card { get; set; }
}
