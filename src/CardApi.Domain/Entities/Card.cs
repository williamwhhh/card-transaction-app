using CardApi.Domain.ValueObjects;

namespace CardApi.Domain.Entities;

public sealed class Card
{
    public Guid Id { get; set; }

    public Money CreditLimit { get; set; } = Money.Zero("USD");

    public List<PurchaseTransaction> Transactions { get; set; } = [];
}
