using DeliverHub.Domain.Common;

namespace DeliverHub.Domain.Orders.Events
{

    public record OrderCreatedEvent(Guid OrderId) : DomainEvent;
}