using System.Threading.Tasks;

namespace DeliverHub.Infrastructure.Orders;

public interface IRabbitMqPublisher
{
    Task PublishAsync(string routingKey, object message);
}