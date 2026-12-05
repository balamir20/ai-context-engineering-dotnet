using DealerPortal.Application.Abstractions;
using DealerPortal.Domain.Entities;
using DealerPortal.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
namespace DealerPortal.Infrastructure.Persistence;

public sealed class DealerPortalDbContext(DbContextOptions<DealerPortalDbContext> options, ICurrentDealer currentDealer)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Dealer> Dealers => Set<Dealer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public int CurrentDealerId => currentDealer.Id;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Dealer>().HasQueryFilter(d => d.Id == CurrentDealerId);
        builder.Entity<Order>().HasQueryFilter(o => o.DealerId == CurrentDealerId);
        builder.Entity<Order>().Ignore(o => o.Total);
        builder.Entity<Order>().HasMany(o => o.Lines).WithOne(l => l.Order).HasForeignKey(l => l.OrderId);
        builder.Entity<Order>().Navigation(o => o.Lines).HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Entity<OrderLine>().Property(l => l.Quantity)
            .HasConversion(q => q.Value, value => Quantity.Create(value).Value);
        builder.Entity<OrderLine>().HasQueryFilter(l => l.Order.DealerId == CurrentDealerId);
    }
}
