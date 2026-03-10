namespace DeliverHub.Domain.Orders;

public class OrderStatusHistory
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime ChangedAt { get; private set; }
    public string ChangedBy { get; private set; } = string.Empty;

    private OrderStatusHistory() { }

    internal OrderStatusHistory(
        Guid id,
        Guid orderId,
        OrderStatus status,
        DateTime changedAt,
        string changedBy) 
    {
        Id = id;
        OrderId = orderId;
        Status = status;
        ChangedAt = changedAt;
        ChangedBy = changedBy;
    }
}