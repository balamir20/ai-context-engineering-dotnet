using DealerPortal.Application.Abstractions;
using DealerPortal.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace DealerPortal.Application.Orders.Commands.RefreshOrderReport;

public sealed record RefreshOrderReportCommand(int DealerId) : IRequest<ReportSnapshot>;
public sealed record ReportSnapshot(int DealerId, int OrderCount, DateTime GeneratedAt);
public sealed class RefreshOrderReportHandler(IApplicationDbContext db)
    : IRequestHandler<RefreshOrderReportCommand, ReportSnapshot>
{
    public async Task<ReportSnapshot> Handle(RefreshOrderReportCommand request, CancellationToken ct)
    {
        var dealer = await db.Dealers.SingleOrDefaultAsync(d => d.Id == request.DealerId, ct)
            ?? throw new NotFoundException("Dealer not found.");
        var count = await db.Orders.CountAsync(o => o.DealerId == dealer.Id, ct);
        return new ReportSnapshot(dealer.Id, count, DateTime.Now);
    }
}
