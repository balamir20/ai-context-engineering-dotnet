using DealerPortal.Domain.Entities;
using DealerPortal.Domain.ValueObjects;
using Xunit;
namespace DealerPortal.UnitTests;

public sealed class DomainTests
{
    [Fact]
    public void Quantity_RejectsZero()
    {
        var result = Quantity.Create(0);
        Assert.True(result.IsFailure);
        Assert.Equal("Quantity.Invalid", result.Error.Code);
    }

    [Fact]
    public void Order_CalculatesTotalFromProductPrice()
    {
        var order = Order.Create(1, DateTimeOffset.UnixEpoch);
        var product = new Product(101, "Brake Pad", 25m);
        Assert.True(order.AddLine(product, Quantity.Create(2).Value).IsSuccess);
        Assert.Equal(50m, order.Total);
    }

    [Fact]
    public void Cancel_AlreadyCancelledOrder_ReturnsFailure()
    {
        var order = Order.Create(1, DateTimeOffset.UnixEpoch);
        Assert.True(order.Cancel(DateTimeOffset.UnixEpoch.AddDays(1)).IsSuccess);
        Assert.True(order.Cancel(DateTimeOffset.UnixEpoch.AddDays(2)).IsFailure);
    }
}
