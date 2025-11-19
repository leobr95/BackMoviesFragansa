using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
namespace Debts.Infrastructure.Cache;
public static class RedisCacheExtensions
{
    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);
    public static async System.Threading.Tasks.Task SetAsync<T>(this IDistributedCache cache, string key, T value, System.TimeSpan ttl, System.Threading.CancellationToken ct = default)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(value, _json);
        var opts = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl };
        await cache.SetAsync(key, bytes, opts, ct);
    }
    public static async System.Threading.Tasks.Task<T?> GetAsync<T>(this IDistributedCache cache, string key, System.Threading.CancellationToken ct = default)
    {
        var bytes = await cache.GetAsync(key, ct);
        if (bytes is null) return default;
        return JsonSerializer.Deserialize<T>(bytes, _json);
    }
}
