using DealerPortal.Application.Common;
using DealerPortal.Application.Abstractions;
using DealerPortal.Application.Orders.Commands.CancelOrder;
using DealerPortal.Application.Orders.Commands.CreateOrder;
using DealerPortal.Application.Orders.Queries.GetOrder;
using DealerPortal.Application.Orders.Queries.ListOrders;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace DealerPortal.Api.Controllers;

[ApiController, Route("api/orders"), Authorize(Roles = "Dealer")]
public sealed class OrdersController(ISender sender, ICurrentDealer dealer) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateOrderCommand command,
        [FromServices] IValidator<CreateOrderCommand> validator,
        CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(command, ct);
        if (!validation.IsValid) return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await sender.Send(command, ct);
        if (result.IsSuccess)
            return CreatedAtAction(nameof(Get),
                new { id = result.Value, dealerId = dealer.Id },
                new { OrderId = result.Value });

        return result.Error.Code switch
        {
            "Product.NotFound" => NotFound(result.Error),
            "Product.Inactive" => Conflict(result.Error),
            _ => BadRequest(result.Error)
        };
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var result = await sender.Send(new ListOrdersQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, [FromQuery] int dealerId, CancellationToken ct)
    {
        try { return Ok(await sender.Send(new GetOrderQuery(id, dealerId), ct)); }
        catch (NotFoundException ex) { return NotFound(new { ex.Message }); }
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, [FromServices] IValidator<CancelOrderCommand> validator, CancellationToken ct)
    {
        var command = new CancelOrderCommand(id);
        var validation = await validator.ValidateAsync(command, ct);
        if (!validation.IsValid) return BadRequest(validation.Errors.Select(e => e.ErrorMessage));
        var result = await sender.Send(command, ct);
        if (result.IsSuccess) return Ok(new { OrderId = result.Value });
        return result.Error.Code == "Order.NotFound" ? NotFound(result.Error) : Conflict(result.Error);
    }
}
