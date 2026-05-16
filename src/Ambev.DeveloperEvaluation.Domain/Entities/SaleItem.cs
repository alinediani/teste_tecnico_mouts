using Ambev.DeveloperEvaluation.Domain.ValueObjects;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class SaleItem
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public Quantity Quantity { get; private set; } = null!;
    public Money UnitPrice { get; private set; } = Money.Zero;
    public Discount Discount { get; private set; } = Discount.None;
    public Money TotalAmount { get; private set; } = Money.Zero;
    public bool IsCancelled { get; private set; }

    private SaleItem() { }

    public SaleItem(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        ProductName = productName;
        Quantity = new Quantity(quantity);
        UnitPrice = Money.From(unitPrice);
        Discount = Discount.For(quantity);
        TotalAmount = ComputeTotal();
    }

    public void Cancel()
    {
        IsCancelled = true;
    }

    public void Update(int quantity, decimal unitPrice)
    {
        Quantity = new Quantity(quantity);
        UnitPrice = Money.From(unitPrice);
        Discount = Discount.For(quantity);
        TotalAmount = ComputeTotal();
    }

    private Money ComputeTotal()
    {
        var gross = UnitPrice.Amount * Quantity.Value;
        return Money.From(Discount.Apply(gross));
    }
}
