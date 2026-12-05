using DealerPortal.Application.Abstractions;
using DealerPortal.Domain.Common;
using DealerPortal.Domain.Entities;
using DealerPortal.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DealerPortal.Application.Orders.Commands.CreateOrder;

public sealed record CreateOrderLine(int ProductId, int Quantity);
public sealed record CreateOrderCommand(IReadOnlyList<CreateOrderLine> Lines) : IRequest<Result<int>>;

public sealed class CreateOrderValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.Lines).NotEmpty();
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(x => x.ProductId).GreaterThan(0);
            line.RuleFor(x => x.Quantity).GreaterThan(0);
        });
        RuleFor(x => x.Lines)
            .Must(lines => lines is not null && lines.Select(line => line.ProductId).Distinct().Count() == lines.Count)
            .WithMessage("An order cannot contain duplicate products.");
    }
}

public sealed class CreateOrderHandler(
    IApplicationDbContext db,
    ICurrentDealer dealer,
    TimeProvider timeProvider)
    : IRequestHandler<CreateOrderCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        if (request.Lines is null || request.Lines.Count == 0)
            return Result<int>.Failure(new Error("Order.Empty", "An order must contain at least one line."));

        if (request.Lines.Select(line => line.ProductId).Distinct().Count() != request.Lines.Count)
            return Result<int>.Failure(new Error("Order.DuplicateProduct", "An order cannot contain duplicate products."));

        var productIds = request.Lines.Select(line => line.ProductId).ToArray();
        var products = await db.Products.Where(product => productIds.Contains(product.Id)).ToListAsync(ct);
        if (products.Count != productIds.Length)
            return Result<int>.Failure(new Error("Product.NotFound", "One or more products were not found."));

        var productsById = products.ToDictionary(product => product.Id);
        var order = Order.Create(dealer.Id, timeProvider.GetUtcNow());

        foreach (var line in request.Lines)
        {
            var quantity = Quantity.Create(line.Quantity);
            if (quantity.IsFailure)
                return Result<int>.Failure(quantity.Error);

            var added = order.AddLine(productsById[line.ProductId], quantity.Value);
            if (added.IsFailure)
                return Result<int>.Failure(added.Error);
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        return Result<int>.Success(order.Id);
    }
}