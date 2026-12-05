using DealerPortal.Application.Abstractions;
using DealerPortal.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace DealerPortal.Application.Products.Queries.ListProducts;
public sealed record ProductDto(int Id, string Name, decimal Price);
public sealed record ListProductsQuery : IRequest<Result<IReadOnlyList<ProductDto>>>;
public sealed class ListProductsHandler(IApplicationDbContext db)
    : IRequestHandler<ListProductsQuery, Result<IReadOnlyList<ProductDto>>>
{
    public async Task<Result<IReadOnlyList<ProductDto>>> Handle(ListProductsQuery request, CancellationToken ct)
    {
        var items = await db.Products.AsNoTracking().Where(p => p.IsActive)
            .OrderBy(p => p.Id).Select(p => new ProductDto(p.Id, p.Name, p.Price)).ToListAsync(ct);
        return Result<IReadOnlyList<ProductDto>>.Success(items);
    }
}
