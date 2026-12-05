using DealerPortal.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace DealerPortal.Application.Abstractions;
public interface IApplicationDbContext
{
    DbSet<Dealer> Dealers { get; }
    DbSet<Product> Products { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderLine> OrderLines { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
