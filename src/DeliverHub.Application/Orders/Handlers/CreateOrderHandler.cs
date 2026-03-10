using MediatR;
using DeliverHub.Domain.Orders;
using DeliverHub.Domain.Orders.Factories;
using DeliverHub.Application.Orders.Commands;

namespace DeliverHub.Application.Orders.Handlers;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _repository;
    private readonly IOrderFactory _factory;

    public CreateOrderHandler(IOrderRepository repository, IOrderFactory factory)
    {
        _repository = repository;
        _factory = factory;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = _factory.Create(
            request.PickupAddress,
            request.DeliveryAddress,
            request.Priority,
            request.PlannedDeliveryTime);

        await _repository.AddAsync(order);

        return order.Id;
    }
}