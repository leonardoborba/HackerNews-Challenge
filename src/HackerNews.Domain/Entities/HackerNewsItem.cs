namespace HackerNews.Domain.Entities;

/// <summary>
/// Normalized story/item snapshot from Hacker News (see item.json schema).
/// <see cref="CommentCount"/> maps from the API field <c>descendants</c> (total comments in the thread).
/// </summary>
public sealed record HackerNewsItem(
    int Id,
    string Type,
    string? Title,
    string? Uri,
    string? PostedBy,
    long UnixTimeSeconds,
    int Score,
    int CommentCount);
