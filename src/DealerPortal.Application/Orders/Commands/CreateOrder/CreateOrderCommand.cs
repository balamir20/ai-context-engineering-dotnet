using DealerPortal.Application.Abstractions;
using DealerPortal.Application.Orders.Queries.ListOrders;
using DealerPortal.Domain.Common;
using DealerPortal.Domain.Entities;
using DealerPortal.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DealerPortal.Application.Orders.Commands.CreateOrder;

public sealed record CreateOrderLine(int ProductId, int Quantity);
public sealed record CreateOrderCommand(IReadOnlyList<CreateOrderLine>? Lines) : IRequest<Result<OrderSummary>>;

public sealed class CreateOrderValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.Lines).NotNull().NotEmpty();
        RuleFor(x => x.Lines).Must(lines => lines is null || lines.All(line => line is not null))
            .WithMessage("Order lines cannot be null.");
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(x => x.ProductId).GreaterThan(0);
            line.RuleFor(x => x.Quantity).GreaterThan(0);
        });
        RuleFor(x => x.Lines).Must(lines => lines is null ||
            (lines.OfType<CreateOrderLine>().Count() == lines.Count &&
             lines.OfType<CreateOrderLine>().Select(line => line.ProductId).Distinct().Count() == lines.Count))
            .WithMessage("A product may only appear once in an order.");
    }
}

public sealed class CreateOrderHandler(IApplicationDbContext db, ICurrentDealer dealer, TimeProvider timeProvider)
    : IRequestHandler<CreateOrderCommand, Result<OrderSummary>>
{
    public async Task<Result<OrderSummary>> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        if (request.Lines is null || request.Lines.Count == 0)
            return Result<OrderSummary>.Failure(new Error("Order.Empty", "Order must contain at least one line."));

        var lines = request.Lines.OfType<CreateOrderLine>().ToList();
        if (lines.Count != request.Lines.Count)
            return Result<OrderSummary>.Failure(new Error("Order.InvalidLine", "Order lines cannot be null."));

        var productIds = lines.Select(line => line.ProductId).Distinct().ToList();
        var products = await db.Products.AsNoTracking().Where(product => productIds.Contains(product.Id))
            .ToDictionaryAsync(product => product.Id, ct);

        var order = Order.Create(dealer.Id, timeProvider.GetUtcNow());
        foreach (var line in lines)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
                return Result<OrderSummary>.Failure(new Error("Product.NotFound", "Product not found."));

            var quantity = Quantity.Create(line.Quantity);
            if (quantity.IsFailure) return Result<OrderSummary>.Failure(quantity.Error);

            var added = order.AddLine(product, quantity.Value);
            if (added.IsFailure) return Result<OrderSummary>.Failure(added.Error);
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        return Result<OrderSummary>.Success(new OrderSummary(
            order.Id, order.DealerId, order.Status.ToString(), order.CreatedAt, order.Total));
    }
}