using DealerPortal.Domain.ValueObjects;
namespace DealerPortal.Domain.Entities;
public sealed class OrderLine
{
    private OrderLine() { }
    internal OrderLine(int productId, Quantity quantity, decimal unitPrice)
    { ProductId = productId; Quantity = quantity; UnitPrice = unitPrice; }
    public int Id { get; private set; }
    public int OrderId { get; private set; }
    public Order Order { get; private set; } = null!;
    public int ProductId { get; private set; }
    public Quantity Quantity { get; private set; } = null!;
    public decimal UnitPrice { get; private set; }
}
