using System.Net;
using System.Text;
using HackerNews.Infrastructure.Clients;

namespace HackerNews.Tests.Clients;

public sealed class HackerNewsApiClientTests
{
    private static HackerNewsApiClient CreateClient(TestHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://hacker-news.firebaseio.com/v0/") };
        return new HackerNewsApiClient(httpClient);
    }

    [Fact]
    public async Task GetBestStoryIdsAsync_ReturnsDeserializedIds()
    {
        var handler = new TestHttpMessageHandler((req, _) =>
        {
            Assert.Contains("beststories.json", req.RequestUri!.ToString(), StringComparison.Ordinal);
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[1,2,3]", Encoding.UTF8, "application/json"),
            };
            return Task.FromResult(response);
        });

        var sut = CreateClient(handler);

        var ids = await sut.GetBestStoryIdsAsync();

        Assert.Equal(new[] { 1, 2, 3 }, ids);
    }

    [Fact]
    public async Task GetBestStoryIdsAsync_WhenBodyNull_ReturnsEmpty()
    {
        var handler = new TestHttpMessageHandler((_, _) =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("null", Encoding.UTF8, "application/json"),
            };
            return Task.FromResult(response);
        });

        var sut = CreateClient(handler);

        var ids = await sut.GetBestStoryIdsAsync();

        Assert.Empty(ids);
    }

    [Fact]
    public async Task GetItemAsync_NotFound_ReturnsNull()
    {
        var handler = new TestHttpMessageHandler((req, _) =>
        {
            Assert.Contains("item/99.json", req.RequestUri!.ToString(), StringComparison.Ordinal);
            var response = new HttpResponseMessage(HttpStatusCode.NotFound);
            return Task.FromResult(response);
        });

        var sut = CreateClient(handler);

        var item = await sut.GetItemAsync(99);

        Assert.Null(item);
    }

    [Fact]
    public async Task GetItemAsync_EmptyBody_ReturnsNull()
    {
        var handler = new TestHttpMessageHandler((_, _) =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("   ", Encoding.UTF8, "application/json"),
            };
            return Task.FromResult(response);
        });

        var sut = CreateClient(handler);

        var item = await sut.GetItemAsync(1);

        Assert.Null(item);
    }

    [Fact]
    public async Task GetItemAsync_ReturnsDeserializedWire()
    {
        var json = """{"id":5,"type":"story","title":"T","url":"https://x","by":"u","time":10,"score":7,"descendants":3}""";
        var handler = new TestHttpMessageHandler((_, _) =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
            return Task.FromResult(response);
        });

        var sut = CreateClient(handler);

        var item = await sut.GetItemAsync(5);

        Assert.NotNull(item);
        Assert.Equal(5, item!.Id);
        Assert.Equal("story", item.Type);
        Assert.Equal("T", item.Title);
        Assert.Equal(7, item.Score);
    }
}
