using System.Threading.Tasks;
using OrderService.Api.Domain;

namespace OrderService.Api.Infrastructure.Notification
{
    public interface INotificationClient
    {
        Task NotifyAsync(Order order);
    }
}