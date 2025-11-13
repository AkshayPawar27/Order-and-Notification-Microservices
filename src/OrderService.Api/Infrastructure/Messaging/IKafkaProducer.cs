using System.Threading.Tasks;
using OrderService.Api.Domain;

namespace OrderService.Api.Infrastructure.Messaging
{
    public interface IKafkaProducer
    {
        Task ProduceAsync(Order order);
    }
}