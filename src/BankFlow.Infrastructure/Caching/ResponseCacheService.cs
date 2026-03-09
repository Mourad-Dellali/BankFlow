using System.Diagnostics.Metrics;
using System.Text.Json;
using BankFlow.Application.Abstractions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace BankFlow.Infrastructure.Caching;

public sealed class ResponseCacheService : IResponseCacheService
{
    private static readonly Meter CacheMeter = new("BankFlow.Cache", "1.0.0");
    private static readonly Counter<long> CacheHitCounter = CacheMeter.CreateCounter<long>("bankflow.cache.hit");
    private static readonly Counter<long> CacheMissCounter = CacheMeter.CreateCounter<long>("bankflow.cache.miss");
    private static readonly Counter<long> CacheSetCounter = CacheMeter.CreateCounter<long>("bankflow.cache.set");

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IDistributedCache _distributedCache;
    private readonly ILogger<ResponseCacheService> _logger;

    public ResponseCacheService(IDistributedCache distributedCache, ILogger<ResponseCacheService> logger)
    {
        _distributedCache = distributedCache;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken)
    {
        var cachedValue = await _distributedCache.GetStringAsync(key, cancellationToken);
        if (string.IsNullOrWhiteSpace(cachedValue))
        {
            CacheMissCounter.Add(1, new KeyValuePair<string, object?>("cache.keyspace", ExtractKeyspace(key)));
            _logger.LogDebug("Cache miss for key {CacheKey}", key);
            return default;
        }

        CacheHitCounter.Add(1, new KeyValuePair<string, object?>("cache.keyspace", ExtractKeyspace(key)));
        _logger.LogDebug("Cache hit for key {CacheKey}", key);
        return JsonSerializer.Deserialize<T>(cachedValue, SerializerOptions);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken)
    {
        var serialized = JsonSerializer.Serialize(value, SerializerOptions);
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = ttl
        };

        CacheSetCounter.Add(1, new KeyValuePair<string, object?>("cache.keyspace", ExtractKeyspace(key)));
        _logger.LogDebug("Cache set for key {CacheKey} with ttl {CacheTtlSeconds}s", key, ttl.TotalSeconds);
        return _distributedCache.SetStringAsync(key, serialized, options, cancellationToken);
    }

    private static string ExtractKeyspace(string key)
    {
        var separatorIndex = key.IndexOf(':');
        return separatorIndex > 0 ? key[..separatorIndex] : key;
    }
}