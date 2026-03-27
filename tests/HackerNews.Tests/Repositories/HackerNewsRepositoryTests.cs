using HackerNews.Domain.Entities;
using HackerNews.Infrastructure;
using HackerNews.Infrastructure.Clients;
using HackerNews.Infrastructure.Repositories;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Moq;

namespace HackerNews.Tests.Repositories;

public sealed class HackerNewsRepositoryTests
{
    private static HackerNewsRepository CreateSut(
        Mock<IHackerNewsApiClient> api,
        IMemoryCache? cache = null,
        int cacheSeconds = 60)
    {
        cache ??= new MemoryCache(new MemoryCacheOptions());
        var options = Options.Create(new HackerNewsOptions { CacheDurationSeconds = cacheSeconds });
        return new HackerNewsRepository(api.Object, cache, options);
    }

    [Fact]
    public async Task GetBestStoryIdsAsync_CallsApiOnceThenUsesCache()
    {
        var api = new Mock<IHackerNewsApiClient>();
        api.Setup(a => a.GetBestStoryIdsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { 10, 20 });

        var cache = new MemoryCache(new MemoryCacheOptions());
        var sut = CreateSut(api, cache);

        var first = await sut.GetBestStoryIdsAsync();
        var second = await sut.GetBestStoryIdsAsync();

        Assert.Equal(new[] { 10, 20 }, first);
        Assert.Equal(first, second);
        api.Verify(a => a.GetBestStoryIdsAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetItemAsync_WhenWireNull_ReturnsNull()
    {
        var api = new Mock<IHackerNewsApiClient>();
        api.Setup(a => a.GetItemAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync((HackerNewsItemWire?)null);

        var sut = CreateSut(api);

        var item = await sut.GetItemAsync(7);

        Assert.Null(item);
    }

    [Fact]
    public async Task GetItemAsync_MapsWireWithDefaults()
    {
        var api = new Mock<IHackerNewsApiClient>();
        api.Setup(a => a.GetItemAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HackerNewsItemWire
            {
                Id = 1,
                Type = null,
                Title = "Hi",
                Url = "https://example.com",
                By = "me",
                Time = null,
                Score = null,
                Descendants = null,
            });

        var sut = CreateSut(api);

        var item = await sut.GetItemAsync(1);

        Assert.NotNull(item);
        Assert.Equal("unknown", item!.Type);
        Assert.Equal("Hi", item.Title);
        Assert.Equal(0, item.UnixTimeSeconds);
        Assert.Equal(0, item.Score);
        Assert.Equal(0, item.CommentCount);
    }

    [Fact]
    public async Task GetBestStoryIdsAsync_WhenCacheDurationSecondsIsZero_StillFetchesFromApi()
    {
        var api = new Mock<IHackerNewsApiClient>();
        api.Setup(a => a.GetBestStoryIdsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { 42 });

        var sut = CreateSut(api, cacheSeconds: 0);

        var ids = await sut.GetBestStoryIdsAsync();

        Assert.Equal(new[] { 42 }, ids);
        api.Verify(a => a.GetBestStoryIdsAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
