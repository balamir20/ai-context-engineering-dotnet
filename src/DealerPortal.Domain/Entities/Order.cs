using DealerPortal.Domain.Common;
using DealerPortal.Domain.ValueObjects;
namespace DealerPortal.Domain.Entities;

public enum OrderStatus { Pending, Cancelled, Completed }

public sealed class Order
{
    private readonly List<OrderLine> _lines = [];
    private Order() { }
    public int Id { get; private set; }
    public int DealerId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? CancelledAt { get; private set; }
    public OrderStatus Status { get; private set; }
    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();
    public decimal Total => _lines.Sum(x => x.Quantity.Value * x.UnitPrice);

    public static Order Create(int dealerId, DateTimeOffset now) => new()
    { DealerId = dealerId, CreatedAt = now, Status = OrderStatus.Pending };

    public Result<bool> AddLine(Product product, Quantity quantity)
    {
        if (Status != OrderStatus.Pending)
            return Result<bool>.Failure(new Error("Order.NotPending", "Order is not pending."));
        if (!product.IsActive)
            return Result<bool>.Failure(new Error("Product.Inactive", "Product is inactive."));
        if (_lines.Any(x => x.ProductId == product.Id))
            return Result<bool>.Failure(new Error("Order.DuplicateProduct", "Product already exists in order."));
        _lines.Add(new OrderLine(product.Id, quantity, product.Price));
        return Result<bool>.Success(true);
    }

    public Result<bool> Cancel(DateTimeOffset now)
    {
        if (Status != OrderStatus.Pending)
            return Result<bool>.Failure(new Error("Order.NotPending", "Order cannot be cancelled."));
        Status = OrderStatus.Cancelled;
        CancelledAt = now;
        return Result<bool>.Success(true);
    }
}
