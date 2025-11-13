using System.Collections.Generic;
using MediatR;
using OrderService.Api.Domain;

namespace OrderService.Api.Features.Orders.Commands
{
    public record CreateOrderCommand(string CustomerId, List<OrderItem> Items) : IRequest<Order>;
}