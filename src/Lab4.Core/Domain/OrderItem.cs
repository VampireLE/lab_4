namespace Lab4.Core.Domain;

public sealed class OrderItem
{
    public string Name { get; }
    public int Quantity { get; }
    public decimal UnitPriceRub { get; }

    public OrderItem(string name, int quantity, decimal unitPriceRub)
    {
        Name = name;
        Quantity = quantity;
        UnitPriceRub = unitPriceRub;
    }

    public decimal LineTotal => UnitPriceRub * Quantity;
}
