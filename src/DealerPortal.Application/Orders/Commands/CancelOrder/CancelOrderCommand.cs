using DealerPortal.Application.Abstractions;
using DealerPortal.Domain.Common;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace DealerPortal.Application.Orders.Commands.CancelOrder;

public sealed record CancelOrderCommand(int OrderId) : IRequest<Result<int>>;
public sealed class CancelOrderValidator : AbstractValidator<CancelOrderCommand>
{
    public CancelOrderValidator() => RuleFor(x => x.OrderId).GreaterThan(0);
}
public sealed class CancelOrderHandler(IApplicationDbContext db, ICurrentDealer dealer, TimeProvider timeProvider)
    : IRequestHandler<CancelOrderCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CancelOrderCommand request, CancellationToken ct)
    {
        var order = await db.Orders.SingleOrDefaultAsync(o => o.Id == request.OrderId && o.DealerId == dealer.Id, ct);
        if (order is null) return Result<int>.Failure(new Error("Order.NotFound", "Order not found."));
        var cancelled = order.Cancel(timeProvider.GetUtcNow());
        if (cancelled.IsFailure) return Result<int>.Failure(cancelled.Error);
        await db.SaveChangesAsync(ct);
        return Result<int>.Success(order.Id);
    }
}
