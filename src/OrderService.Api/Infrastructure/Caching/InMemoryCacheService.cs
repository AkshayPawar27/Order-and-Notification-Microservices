using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace OrderService.Api.Infrastructure.Caching
{
    public class InMemoryCacheService : ICacheService
    {
        private record CacheEntry(object Value, DateTime Expiry);
        private readonly ConcurrentDictionary<string, CacheEntry> _cache = new();

        public Task<T?> GetAsync<T>(string key)
        {
            if (_cache.TryGetValue(key, out var entry))
            {
                if (entry.Expiry > DateTime.UtcNow)
                {
                    return Task.FromResult((T?)entry.Value);
                }
                _cache.TryRemove(key, out _);
            }
            return Task.FromResult<T?>(default);
        }

        public Task SetAsync<T>(string key, T value, TimeSpan expiration)
        {
            _cache[key] = new CacheEntry(value!, DateTime.UtcNow.Add(expiration));
            return Task.CompletedTask;
        }
    }
}