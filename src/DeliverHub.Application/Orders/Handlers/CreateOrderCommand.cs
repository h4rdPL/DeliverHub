using DeliverHub.Domain.Orders;
using MediatR;

namespace DeliverHub.Application.Orders.Commands;

public record CreateOrderCommand(
    string PickupAddress,
    string DeliveryAddress,
    OrderPriority Priority,
    DateTime PlannedDeliveryTime
) : IRequest<Guid>;