using DeliverHub.Domain.Common;

namespace DeliverHub.Domain.Orders.Events;

public record OrderDeliveredEvent(Guid OrderId) : DomainEvent;