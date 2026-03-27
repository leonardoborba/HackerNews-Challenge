using HackerNews.Application.DTOs;

namespace HackerNews.Application.Services;

public interface IBestStoriesService
{
    Task<IReadOnlyList<BestStoryDto>> GetBestStoriesAsync(int count, CancellationToken cancellationToken = default);
}
