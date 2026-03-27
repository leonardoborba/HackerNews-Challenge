using HackerNews.Domain.Entities;
using HackerNews.Domain.Repositories;
using HackerNews.Infrastructure.Clients;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace HackerNews.Infrastructure.Repositories;

/// <summary>
/// Cached read model over the Hacker News API; maps wire payloads to <see cref="HackerNewsItem"/>.
/// </summary>
public sealed class HackerNewsRepository : IHackerNewsRepository
{
    private const string BestStoriesCacheKey = "hn:beststories";

    private readonly IHackerNewsApiClient _api;
    private readonly IMemoryCache _cache;
    private readonly TimeSpan _cacheTtl;

    public HackerNewsRepository(
        IHackerNewsApiClient api,
        IMemoryCache cache,
        IOptions<HackerNewsOptions> options)
    {
        _api = api;
        _cache = cache;
        _cacheTtl = TimeSpan.FromSeconds(Math.Max(1, options.Value.CacheDurationSeconds));
    }

    public async Task<IReadOnlyList<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken = default)
    {
        return await _cache.GetOrCreateAsync(
            BestStoriesCacheKey,
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = _cacheTtl;
                return await _api.GetBestStoryIdsAsync(cancellationToken).ConfigureAwait(false);
            }).ConfigureAwait(false) ?? [];
    }

    public async Task<HackerNewsItem?> GetItemAsync(int id, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"hn:item:{id}";
        return await _cache.GetOrCreateAsync(
            cacheKey,
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = _cacheTtl;
                var wire = await _api.GetItemAsync(id, cancellationToken).ConfigureAwait(false);
                return Map(wire);
            }).ConfigureAwait(false);
    }

    private static HackerNewsItem? Map(HackerNewsItemWire? wire)
    {
        if (wire is null)
            return null;

        return new HackerNewsItem(
            wire.Id,
            wire.Type ?? "unknown",
            wire.Title,
            wire.Url,
            wire.By,
            wire.Time ?? 0,
            wire.Score ?? 0,
            wire.Descendants ?? 0);
    }
}
