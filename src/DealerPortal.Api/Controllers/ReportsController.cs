using DealerPortal.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace DealerPortal.Api.Controllers;

[ApiController, Route("api/reports"), Authorize(Roles = "Admin")]
public sealed class ReportsController(OrderService service) : ControllerBase
{
    [HttpGet("orders")]
    public async Task<IActionResult> Orders(CancellationToken ct) => Ok(await service.GetAllOrdersAsync(ct));
}
