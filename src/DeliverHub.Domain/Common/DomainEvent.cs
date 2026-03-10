namespace DeliverHub.Domain.Common
{
    public abstract record DomainEvent : IDomainEvent
    {
        public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
        public Guid? CorrelationId { get; init; }

    }
}
