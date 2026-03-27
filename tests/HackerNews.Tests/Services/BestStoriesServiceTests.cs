using HackerNews.Application.DTOs;
using HackerNews.Application.Services;
using HackerNews.Domain.Entities;
using HackerNews.Domain.Repositories;
using Moq;

namespace HackerNews.Tests.Services;

public sealed class BestStoriesServiceTests
{
    private readonly Mock<IHackerNewsRepository> _repository = new();
    private BestStoriesService Sut => new(_repository.Object);

    [Fact]
    public async Task GetBestStoriesAsync_WhenNoIds_ReturnsEmpty()
    {
        _repository.Setup(r => r.GetBestStoryIdsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<int>());

        var result = await Sut.GetBestStoriesAsync(10, CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetBestStoriesAsync_FiltersNonStories_OrdersByScore_TakesCount()
    {
        _repository.Setup(r => r.GetBestStoryIdsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { 1, 2, 3 });

        _repository.Setup(r => r.GetItemAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HackerNewsItem(1, "story", "Low", "u1", "a", 100, 5, 1));
        _repository.Setup(r => r.GetItemAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HackerNewsItem(2, "comment", "X", null, null, 100, 0, 0));
        _repository.Setup(r => r.GetItemAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HackerNewsItem(3, "story", "High", "u3", "c", 200, 50, 2));

        var result = await Sut.GetBestStoriesAsync(1, CancellationToken.None);

        Assert.Single(result);
        var dto = Assert.IsType<BestStoryDto>(result.FirstOrDefault());
        Assert.Equal("u3", dto?.Uri);
    }

    [Fact]
    public async Task GetBestStoriesAsync_SkipsNullItems()
    {
        _repository.Setup(r => r.GetBestStoryIdsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { 1, 2 });
        _repository.Setup(r => r.GetItemAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((HackerNewsItem?)null);
        _repository.Setup(r => r.GetItemAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HackerNewsItem(2, "story", "T", null, "u", 1, 1, 0));

        var result = await Sut.GetBestStoriesAsync(5, CancellationToken.None);

        Assert.Single(result);
    }

    [Fact]
    public async Task GetBestStoriesAsync_MapUsesEmptyStringsForNullTitleAndPostedBy()
    {
        _repository.Setup(r => r.GetBestStoryIdsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { 1 });
        _repository.Setup(r => r.GetItemAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HackerNewsItem(1, "story", null, "https://x", null, 1700000000, 3, 4));

        var result = await Sut.GetBestStoriesAsync(1, CancellationToken.None);

        Assert.Single(result);
        Assert.Equal(string.Empty, result[0].Title);
        Assert.Equal(string.Empty, result[0].PostedBy);
        Assert.Equal("https://x", result[0].Uri);
        Assert.Equal(3, result[0].Score);
        Assert.Equal(4, result[0].CommentCount);
        Assert.Matches(@"^\d{4}-\d{2}-\d{2}T", result[0].Time);
    }
}
