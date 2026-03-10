namespace DeliverHub.Domain.Orders;


public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<Order?> GetByIdAsync(Guid orderId);
    Task UpdateAsync(Order order);
}