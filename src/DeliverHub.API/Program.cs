using DeliverHub.Application.Orders.Handlers;
using DeliverHub.Domain.Orders;
using DeliverHub.Domain.Orders.Factories;
using DeliverHub.Infrastructure;
using DeliverHub.Infrastructure.Orders;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMediatR(typeof(CreateOrderHandler).Assembly);

builder.Services.AddScoped<IOrderFactory, OrderFactory>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IRabbitMqPublisher, RabbitMqPublisher>();

builder.Services.AddDbContext<DeliverHubDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "DeliverHub API";
    });
}

app.UseHttpsRedirection();

app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { Status = "Healthy" }));

app.Run();