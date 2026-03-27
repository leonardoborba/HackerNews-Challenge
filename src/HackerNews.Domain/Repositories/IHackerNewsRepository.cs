using HackerNews.Domain;
using HackerNews.Domain.Entities;

namespace HackerNews.Domain.Repositories;

/// <summary>
/// Read access to Hacker News story data (backed by the public Firebase API in infrastructure).
/// </summary>
public interface IHackerNewsRepository
{
    Task<IReadOnlyList<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken = default);

    Task<HackerNewsItem?> GetItemAsync(int id, CancellationToken cancellationToken = default);
}
