using System;

namespace DeliverHub.Domain.Orders.Factories;

public interface IOrderFactory
{

    Order Create(
        string pickupAddress,
        string deliveryAddress,
        OrderPriority priority,
        DateTime plannedDeliveryTime);
}