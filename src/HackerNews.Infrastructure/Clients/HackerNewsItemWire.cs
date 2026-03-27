namespace HackerNews.Infrastructure.Clients;

/// <summary>
/// Wire DTO for <c>item/{id}.json</c> (deserialization only; mapped to <see cref="HackerNews.Domain.HackerNewsItem"/> in the repository).
/// </summary>
public sealed class HackerNewsItemWire
{
    public int Id { get; set; }
    public string? Type { get; set; }
    public string? Title { get; set; }
    public string? Url { get; set; }
    public string? By { get; set; }
    public long? Time { get; set; }
    public int? Score { get; set; }
    public int? Descendants { get; set; }
}
