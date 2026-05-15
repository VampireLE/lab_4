namespace Lab4.Core.Domain;

public sealed class Order
{
    public Guid Id { get; }
    public LoyaltyTier Tier { get; }
    public IReadOnlyList<OrderItem> Items { get; }

    public Order(Guid id, LoyaltyTier tier, IEnumerable<OrderItem> items)
    {
        Id = id;
        Tier = tier;
        Items = items.ToList().AsReadOnly();
    }
}
