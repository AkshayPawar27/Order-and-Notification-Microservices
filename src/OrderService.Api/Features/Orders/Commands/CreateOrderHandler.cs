using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using OrderService.Api.Domain;
using OrderService.Api.Infrastructure.Messaging;
using OrderService.Api.Infrastructure.Notification;
using OrderService.Api.Infrastructure.Persistence;
using OrderService.Api.Shared;
using OrderService.Api.Features.Orders.Commands;

namespace OrderService.Api.Features.Orders.Commands
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Order>
    {
        private readonly IOrderRepository _repo;
        private readonly INotificationClient _notificationClient;
        private readonly IKafkaProducer _kafkaProducer;
        private readonly ILogger<CreateOrderHandler> _logger;
        private readonly IAuditTagProvider _audit;

        public CreateOrderHandler(IOrderRepository repo, INotificationClient notificationClient, IKafkaProducer kafkaProducer, ILogger<CreateOrderHandler> logger, IAuditTagProvider audit)
        {
            _repo = repo;
            _notificationClient = notificationClient;
            _kafkaProducer = kafkaProducer;
            _logger = logger;
            _audit = audit;
        }

        public async Task<Order> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var order = new Order
            {
                CustomerId = request.CustomerId,
                Items = request.Items ?? new System.Collections.Generic.List<OrderItem>(),
                Status = OrderStatus.Pending
            };

            await _repo.AddAsync(order);

            _logger.LogInformation("{Audit} - Order created {OrderId}", _audit.Get(), order.OrderId);

            if (order.Status != OrderStatus.Cancelled)
            {
                await _notificationClient.NotifyAsync(order);
                await _kafkaProducer.ProduceAsync(order);
            }

            var totalQty = order.Items.Sum(i => i.Quantity);
            if (order.Status == OrderStatus.Confirmed && totalQty > 10)
            {
                _logger.LogWarning("{Audit} - Potential fraud detected: High-volume confirmed order.", _audit.Get());
            }

            return order;
        }
    }
}