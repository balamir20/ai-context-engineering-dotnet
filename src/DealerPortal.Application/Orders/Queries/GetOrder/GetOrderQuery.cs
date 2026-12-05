using DealerPortal.Application.Abstractions;
using DealerPortal.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace DealerPortal.Application.Orders.Queries.GetOrder;
public sealed record OrderLineDetails(int ProductId, int Quantity, decimal UnitPrice);
public sealed record OrderDetails(int Id, int DealerId, string Status, decimal Total, IReadOnlyList<OrderLineDetails> Lines);
public sealed record GetOrderQuery(int OrderId, int DealerId) : IRequest<OrderDetails>;
public sealed class GetOrderHandler(IApplicationDbContext db) : IRequestHandler<GetOrderQuery, OrderDetails>
{
    public async Task<OrderDetails> Handle(GetOrderQuery request, CancellationToken ct)
    {
        var order = await db.Orders.AsNoTracking().Include(o => o.Lines)
            .SingleOrDefaultAsync(o => o.Id == request.OrderId && o.DealerId == request.DealerId, ct)
            ?? throw new NotFoundException("Order not found.");
        return new OrderDetails(order.Id, order.DealerId, order.Status.ToString(), order.Total,
            order.Lines.Select(l => new OrderLineDetails(l.ProductId, l.Quantity.Value, l.UnitPrice)).ToList());
    }
}
