namespace DeliverHub.Domain.Orders;

public enum OrderStatus
{
    CREATED,
    WAITING_FOR_COURIER,
    COURIER_ASSIGNED,
    PICKED_UP,
    IN_DELIVERY,
    DELIVERED,
    CANCELLED
}