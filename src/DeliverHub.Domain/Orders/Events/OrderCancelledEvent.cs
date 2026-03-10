using DeliverHub.Domain.Common;

namespace DeliverHub.Domain.Orders.Events;

public record OrderCancelledEvent(Guid OrderId) : DomainEvent;