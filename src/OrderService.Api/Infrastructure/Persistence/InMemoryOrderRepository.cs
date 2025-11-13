using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using OrderService.Api.Domain;

namespace OrderService.Api.Infrastructure.Persistence
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly ConcurrentDictionary<Guid, Order> _store = new();

        public Task AddAsync(Order order)
        {
            _store[order.OrderId] = order;
            return Task.CompletedTask;
        }

        public Task<Order?> GetAsync(Guid orderId)
        {
            _store.TryGetValue(orderId, out var order);
            return Task.FromResult(order);
        }
    }
}