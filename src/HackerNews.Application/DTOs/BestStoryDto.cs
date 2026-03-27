namespace HackerNews.Application.DTOs;

public sealed record BestStoryDto(
    string Title,
    string? Uri,
    string PostedBy,
    string Time,
    int Score,
    int CommentCount);
