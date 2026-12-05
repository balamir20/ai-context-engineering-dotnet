using DealerPortal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace DealerPortal.Infrastructure.Services;
public sealed class OrderService(DealerPortalDbContext db)
{
    public async Task<IReadOnlyList<DealerOrderReport>> GetAllOrdersAsync(CancellationToken ct)
    {
        var orders = await db.Orders.IgnoreQueryFilters().AsNoTracking().ToListAsync(ct);
        return orders.GroupBy(o => o.DealerId).Select(g =>
            new DealerOrderReport(g.Key, g.Count(), DateTime.Now)).ToList();
    }
}
public sealed record DealerOrderReport(int DealerId, int Count, DateTime GeneratedAt);
