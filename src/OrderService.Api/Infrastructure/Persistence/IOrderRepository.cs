using System;
using System.Threading.Tasks;
using OrderService.Api.Domain;

namespace OrderService.Api.Infrastructure.Persistence
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<Order?> GetAsync(Guid orderId);
    }
}