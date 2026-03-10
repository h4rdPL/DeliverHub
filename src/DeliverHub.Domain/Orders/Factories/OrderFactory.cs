using System;
using DeliverHub.Domain.Orders.Events;

namespace DeliverHub.Domain.Orders.Factories;

public class OrderFactory : IOrderFactory
{
    public Order Create(
        string pickupAddress,
        string deliveryAddress,
        OrderPriority priority,
        DateTime plannedDeliveryTime)
    {
        var order = new Order(
            Guid.NewGuid(),
            pickupAddress,
            deliveryAddress,
            priority,
            plannedDeliveryTime);

        order.AddDomainEvent(new OrderCreatedEvent(order.Id));

        return order;
    }
}