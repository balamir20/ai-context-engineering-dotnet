using System.Security.Claims;
using DealerPortal.Application.Abstractions;
namespace DealerPortal.Api.Security;
public sealed class CurrentDealer(IHttpContextAccessor accessor) : ICurrentDealer
{
    public int Id => int.TryParse(accessor.HttpContext?.User.FindFirstValue("dealer_id"), out var id) ? id : 0;
}
