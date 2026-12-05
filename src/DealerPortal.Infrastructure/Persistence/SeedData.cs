using DealerPortal.Domain.Entities;
using DealerPortal.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
namespace DealerPortal.Infrastructure.Persistence;
public static class SeedData
{
    public static async Task InitializeAsync(DealerPortalDbContext db)
    {
        if (await db.Products.AnyAsync()) return;
        db.Dealers.AddRange(new Dealer(1, "North Dealer"), new Dealer(2, "South Dealer"));
        var a = new Product(101, "Brake Pad", 1200m);
        var b = new Product(102, "Oil Filter", 350m);
        var c = new Product(103, "Old Battery", 2100m, false);
        db.Products.AddRange(a, b, c);
        var order1 = Order.Create(1, new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero));
        var order2 = Order.Create(2, new DateTimeOffset(2026, 1, 2, 10, 0, 0, TimeSpan.Zero));
        _ = order1.AddLine(a, Quantity.Create(2).Value);
        _ = order2.AddLine(b, Quantity.Create(3).Value);
        db.Orders.AddRange(order1, order2);
        await db.SaveChangesAsync();
    }
}
