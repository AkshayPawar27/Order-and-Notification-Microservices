using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using OrderService.Api.Domain;

namespace OrderService.Api.Infrastructure.Messaging
{
    public class NoOpKafkaProducer : IKafkaProducer
    {
        private readonly ILogger<NoOpKafkaProducer> _logger;
        private readonly IConfiguration _config;

        public NoOpKafkaProducer(ILogger<NoOpKafkaProducer> logger, IConfiguration config)
        {
            _logger = logger;
            _config = config;
        }

        public Task ProduceAsync(Order order)
        {
            var topic = _config.GetValue<string>("Kafka:Topic") ?? "orders.created";
            _logger.LogInformation(
                "[Kafka] Would produce message to {Topic}: OrderId={OrderId} Timestamp={Ts}",
                topic,
                order.OrderId,
                order.Timestamp
            );
            return Task.CompletedTask;
        }
    }
}