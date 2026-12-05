using DealerPortal.Application.Abstractions;
using DealerPortal.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace DealerPortal.Application.Orders.Queries.ListOrders;
public sealed record OrderSummary(int Id, int DealerId, string Status, DateTimeOffset CreatedAt, decimal Total);
public sealed record ListOrdersQuery : IRequest<Result<IReadOnlyList<OrderSummary>>>;
public sealed class ListOrdersHandler(IApplicationDbContext db, ICurrentDealer dealer)
    : IRequestHandler<ListOrdersQuery, Result<IReadOnlyList<OrderSummary>>>
{
    public async Task<Result<IReadOnlyList<OrderSummary>>> Handle(ListOrdersQuery request, CancellationToken ct)
    {
        var orders = await db.Orders.AsNoTracking().Include(o => o.Lines)
            .Where(o => o.DealerId == dealer.Id).OrderBy(o => o.Id).ToListAsync(ct);
        return Result<IReadOnlyList<OrderSummary>>.Success(orders.Select(o =>
            new OrderSummary(o.Id, o.DealerId, o.Status.ToString(), o.CreatedAt, o.Total)).ToList());
    }
}
