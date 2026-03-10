using Microsoft.AspNetCore.Mvc;
using MediatR;
using DeliverHub.Application.Orders.Commands;
using DeliverHub.Domain.Orders;

namespace DeliverHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
    {
        var command = new CreateOrderCommand(
            request.PickupAddress,
            request.DeliveryAddress,
            request.Priority,
            request.PlannedDeliveryTime);

        var orderId = await _mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { id = orderId }, new { Id = orderId });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {

        return Ok(new { Id = id });
    }
}

public class CreateOrderRequest
{
    public string PickupAddress { get; set; }
    public string DeliveryAddress { get; set; }
    public OrderPriority Priority { get; set; }
    public DateTime PlannedDeliveryTime { get; set; }
}