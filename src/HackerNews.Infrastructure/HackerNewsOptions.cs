namespace HackerNews.Infrastructure;

public sealed class HackerNewsOptions
{
    public const string SectionName = "HackerNews";

    /// <summary>
    /// Base URL including trailing slash, e.g. https://hacker-news.firebaseio.com/v0/
    /// </summary>
    public string BaseUrl { get; set; } = "https://hacker-news.firebaseio.com/v0/";

    /// <summary>
    /// Cache duration for beststories.json and item/{id}.json responses.
    /// </summary>
    public int CacheDurationSeconds { get; set; } = 180;
}
