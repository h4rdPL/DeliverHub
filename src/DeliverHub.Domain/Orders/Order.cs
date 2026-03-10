using DeliverHub.Domain.Common;
using DeliverHub.Domain.Orders.Events;

namespace DeliverHub.Domain.Orders;

public class Order
{
    private readonly List<OrderStatusHistory> _history = new();

    public Guid Id { get; private set; }

    public string PickupAddress { get; private set; }

    public string DeliveryAddress { get; private set; }

    public OrderStatus Status { get; private set; }

    public OrderPriority Priority { get; private set; }

    public DateTime PlannedDeliveryTime { get; private set; }

    public IReadOnlyCollection<OrderStatusHistory> History => _history.AsReadOnly();

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    internal Order(
        Guid id,
        string pickupAddress,
        string deliveryAddress,
        OrderPriority priority,
        DateTime plannedDeliveryTime)
    {
        Id = id;
        PickupAddress = pickupAddress;
        DeliveryAddress = deliveryAddress;
        Priority = priority;
        PlannedDeliveryTime = plannedDeliveryTime;

        ChangeStatus(OrderStatus.CREATED);
    }

    public void Cancel()
    {
        if (Status == OrderStatus.DELIVERED)
            throw new InvalidOperationException("Delivered order cannot be cancelled");

        ChangeStatus(OrderStatus.CANCELLED);

        AddDomainEvent(new OrderCancelledEvent(Id));
    }

    public void AssignCourier(Guid courierId)
    {
        if (Status != OrderStatus.WAITING_FOR_COURIER)
            throw new InvalidOperationException("Order not ready for assignment");

        ChangeStatus(OrderStatus.COURIER_ASSIGNED);
    }

    public void PickUp()
    {
        ChangeStatus(OrderStatus.PICKED_UP);
    }

    public void StartDelivery()
    {
        ChangeStatus(OrderStatus.IN_DELIVERY);
    }

    public void Deliver()
    {
        ChangeStatus(OrderStatus.DELIVERED);

        AddDomainEvent(new OrderDeliveredEvent(Id));
    }

    private void ChangeStatus(OrderStatus status)
    {
        Status = status;

        _history.Add(new OrderStatusHistory(
            Guid.NewGuid(),
            Id,
            status,
            DateTime.UtcNow,
            "SYSTEM"));
    }

    internal void AddDomainEvent(IDomainEvent domainEvent)
        => _domainEvents.Add(domainEvent);

    public void ClearEvents()
        => _domainEvents.Clear();
}