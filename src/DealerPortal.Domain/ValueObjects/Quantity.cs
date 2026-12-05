using DealerPortal.Domain.Common;
namespace DealerPortal.Domain.ValueObjects;

public sealed record Quantity
{
    public int Value { get; }
    private Quantity(int value) => Value = value;
    public static Result<Quantity> Create(int value) => value > 0
        ? Result<Quantity>.Success(new Quantity(value))
        : Result<Quantity>.Failure(new Error("Quantity.Invalid", "Quantity must be positive."));
}
