using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using OrderService.Api.Domain;
using OrderService.Api.Features.Orders.Commands;
using OrderService.Api.Infrastructure.Messaging;
using OrderService.Api.Infrastructure.Notification;
using OrderService.Api.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;
using OrderService.Api.Shared;

namespace OrderService.Api.Tests
{
    public class CreateOrderHandlerTests
    {
        [Fact]
        public async Task CreateOrder_PublishesNotificationAndKafka()
        {
            var repo = new InMemoryOrderRepository();
            var mockNotif = new Mock<INotificationClient>();
            var mockKafka = new Mock<IKafkaProducer>();
            var logger = new Mock<ILogger<CreateOrderHandler>>();
            var audit = new AuditTagProvider();

            var handler = new OrderService.Api.Features.Orders.Commands.CreateOrderHandler(repo, mockNotif.Object, mockKafka.Object, logger.Object, audit);

            var cmd = new CreateOrderCommand("cust-1", new List<OrderItem> { new OrderItem { ProductId="p1", Quantity=2 }});
            var result = await handler.Handle(cmd, CancellationToken.None);

            Assert.NotNull(result);
            mockNotif.Verify(x => x.NotifyAsync(It.IsAny<Order>()), Times.Once);
            mockKafka.Verify(x => x.ProduceAsync(It.IsAny<Order>()), Times.Once);
        }
    }
}