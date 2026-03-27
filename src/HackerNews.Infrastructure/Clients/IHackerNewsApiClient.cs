namespace HackerNews.Infrastructure.Clients;

/// <summary>
/// Thin HTTP adapter for <c>https://hacker-news.firebaseio.com/v0/</c> (no caching).
/// </summary>
public interface IHackerNewsApiClient
{
    Task<IReadOnlyList<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken = default);

    Task<HackerNewsItemWire?> GetItemAsync(int id, CancellationToken cancellationToken = default);
}
