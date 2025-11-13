using System;
using MediatR;
using OrderService.Api.Domain;

namespace OrderService.Api.Features.Orders.Queries
{
    public record GetOrderQuery(Guid OrderId) : IRequest<Order?>;
}