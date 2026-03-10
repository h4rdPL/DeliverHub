using System;
using System.Threading.Tasks;
using DeliverHub.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace DeliverHub.Infrastructure.Orders;

public class OrderRepository : IOrderRepository
{
    private readonly DeliverHubDbContext _dbContext;

    public OrderRepository(DeliverHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Order order)
    {
        await _dbContext.Orders.AddAsync(order);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<Order?> GetByIdAsync(Guid orderId)
    {
        return await _dbContext.Orders
            .Include(o => o.History)
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }

    public async Task UpdateAsync(Order order)
    {
        _dbContext.Orders.Update(order);
        await _dbContext.SaveChangesAsync();
    }
}