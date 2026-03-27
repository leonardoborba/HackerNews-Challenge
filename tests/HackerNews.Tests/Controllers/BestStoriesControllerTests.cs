using HackerNews.Api.Controllers;
using HackerNews.Application.DTOs;
using HackerNews.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HackerNews.Tests.Controllers;

public sealed class BestStoriesControllerTests
{
    private readonly Mock<IBestStoriesService> _service = new();

    private BestStoriesController Sut => new(_service.Object);

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(501)]
    public async Task GetAsync_InvalidN_ReturnsBadRequest(int n)
    {
        var result = await Sut.GetAsync(n, CancellationToken.None);

        var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Query parameter n must be between 1 and 500.", bad.Value);
    }

    [Fact]
    public async Task GetAsync_ValidN_ReturnsOkWithStories()
    {
        var dtos = new List<BestStoryDto>
        {
            new("a", "u", "p", "2020-01-01T00:00:00+00:00", 1, 0),
        };
        _service.Setup(s => s.GetBestStoriesAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dtos);

        var result = await Sut.GetAsync(3, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(dtos, ok.Value);
    }
}
