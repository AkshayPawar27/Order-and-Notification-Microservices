using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using OrderService.Api.Domain;
using OrderService.Api.Infrastructure.Persistence;
using OrderService.Api.Infrastructure.Caching;
using OrderService.Api.Features.Orders.Queries;

namespace OrderService.Api.Features.Orders.Queries
{
    public class GetOrderHandler : IRequestHandler<GetOrderQuery, Order?>
    {
        private readonly IOrderRepository _repo;
        private readonly ICacheService _cache;
        private readonly ILogger<GetOrderHandler> _logger;

        public GetOrderHandler(IOrderRepository repo, ICacheService cache, ILogger<GetOrderHandler> logger)
        {
            _repo = repo;
            _cache = cache;
            _logger = logger;
        }

        public async Task<Order?> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        {
            var cacheKey = $"order:{request.OrderId}";
            var cached = await _cache.GetAsync<Order?>(cacheKey);
            if (cached != null)
            {
                _logger.LogInformation("Cache hit for {OrderId}", request.OrderId);
                return cached;
            }

            var order = await _repo.GetAsync(request.OrderId);
            if (order != null)
            {
                await _cache.SetAsync(cacheKey, order, System.TimeSpan.FromMinutes(5));
            }

            return order;
        }
    }
}