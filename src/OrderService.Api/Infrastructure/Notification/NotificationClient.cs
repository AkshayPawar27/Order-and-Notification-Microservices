using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using OrderService.Api.Domain;

namespace OrderService.Api.Infrastructure.Notification
{
    public class NotificationClient : INotificationClient
    {
        private readonly HttpClient _http;
        private readonly ILogger<NotificationClient> _logger;

        public NotificationClient(HttpClient http, ILogger<NotificationClient> logger)
        {
            _http = http;
            _logger = logger;
        }

        public async Task NotifyAsync(Order order)
        {
            try
            {
                var url = "/notify";
                var resp = await _http.PostAsJsonAsync(url, order);
                if (resp.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Notification sent for {OrderId}", order.OrderId);
                }
                else
                {
                    _logger.LogWarning("Notification returned {Status}", resp.StatusCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to notify");
                throw;
            }
        }
    }
}