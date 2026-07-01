using System.Text.Json;
using System.Text.Json.Serialization;
using EnterpriseIntegration.Application.Abstractions;
using EnterpriseIntegration.Application.IntegrationJobs;
using Microsoft.Extensions.Caching.Distributed;

namespace EnterpriseIntegration.Infrastructure.Caching;

public sealed class DistributedIntegrationCache : IIntegrationCache
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly IDistributedCache _cache;

    public DistributedIntegrationCache(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<IntegrationJobResponse?> GetJobAsync(Guid id, CancellationToken cancellationToken)
    {
        var cachedValue = await _cache.GetStringAsync(GetCacheKey(id), cancellationToken);
        return cachedValue is null
            ? null
            : JsonSerializer.Deserialize<IntegrationJobResponse>(cachedValue, SerializerOptions);
    }

    public Task RemoveJobAsync(Guid id, CancellationToken cancellationToken)
    {
        return _cache.RemoveAsync(GetCacheKey(id), cancellationToken);
    }

    public Task SetJobAsync(IntegrationJobResponse job, CancellationToken cancellationToken)
    {
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15)
        };

        return _cache.SetStringAsync(
            GetCacheKey(job.Id),
            JsonSerializer.Serialize(job, SerializerOptions),
            cacheOptions,
            cancellationToken);
    }

    private static string GetCacheKey(Guid id)
    {
        return $"integration-jobs:{id:N}";
    }
}
