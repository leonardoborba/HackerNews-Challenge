using System.Globalization;
using HackerNews.Application.DTOs;
using HackerNews.Domain.Entities;
using HackerNews.Domain.Repositories;

namespace HackerNews.Application.Services;

public sealed class BestStoriesService : IBestStoriesService
{
    private const int MaxConcurrentRequests = 8;
    private readonly IHackerNewsRepository _repository;

    public BestStoriesService(IHackerNewsRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<BestStoryDto>> GetBestStoriesAsync(int count, CancellationToken cancellationToken = default)
    {
        var ids = await _repository.GetBestStoryIdsAsync(cancellationToken).ConfigureAwait(false);
        if (ids.Count == 0)
            return [];

        using var gate = new SemaphoreSlim(MaxConcurrentRequests);
        var tasks = ids.Select(async id =>
        {
            await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                return await _repository.GetItemAsync(id, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                gate.Release();
            }
        });

        var results = await Task.WhenAll(tasks).ConfigureAwait(false);

        return results
            .OfType<HackerNewsItem>()
            .Where(i => string.Equals(i.Type, "story", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(i => i.Score)
            .Take(count)
            .Select(Map)
            .ToList();
    }

    private static BestStoryDto Map(HackerNewsItem item)
    {
        var timeIso = DateTimeOffset.FromUnixTimeSeconds(item.UnixTimeSeconds)
            .ToString("yyyy-MM-dd'T'HH:mm:ssK", CultureInfo.InvariantCulture);

        return new BestStoryDto(
            item.Title ?? string.Empty,
            item.Uri,
            item.PostedBy ?? string.Empty,
            timeIso,
            item.Score,
            item.CommentCount);
    }
}
