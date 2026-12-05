# DealerPortal project instructions

## Architecture
- Keep controllers thin: HTTP concerns only.
- Handlers orchestrate use cases; entities and value objects enforce domain rules.
- Expected business failures return `Result<T>`; do not throw for those failures.
- Represent order quantities with `Quantity` in the domain. DTOs may use primitives.

## Security and order rules
- Never accept `DealerId` from the request. Read it from `ICurrentDealer`.
- Keep dealer-owned reads and writes tenant-scoped; a dealer must not affect another dealer's data.
- Read price from `Product.Price` on the server; never trust client-supplied price or totals.
- Reject empty orders, duplicate product IDs, inactive or missing products, and nonpositive quantities.
- Do not use `IgnoreQueryFilters` for dealer operations.

## Technical constraints
- Use injected `TimeProvider`, not `DateTime.Now` or `DateTime.UtcNow`, so time is testable.
- Avoid database queries in loops; fetch necessary products in bulk.
- Do not introduce NuGet packages without approval.

## Existing patterns
- `OrderService` and `ReportsController` are legacy reporting code; do not modify or copy them for new order features.
- Exception-based handlers and request-supplied dealer IDs are older patterns, not the standard for new features.
- Reference: `src/DealerPortal.Application/Orders/Commands/CancelOrder/CancelOrderCommand.cs`.
- Do not refactor unrelated legacy code as part of a new feature.

## Verification
- Run `dotnet build` and `dotnet test` after changes.
- Add tests for new behavior, including successful and rejected requests and dealer isolation.
- Report any checks you could not run.
