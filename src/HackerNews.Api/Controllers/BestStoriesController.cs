using HackerNews.Application.DTOs;
using HackerNews.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace HackerNews.Api.Controllers;

[ApiController]
[Route("api/best-stories")]
public sealed class BestStoriesController : ControllerBase
{
    private readonly IBestStoriesService _service;

    public BestStoriesController(IBestStoriesService service)
    {
        _service = service;
    }

    /// <summary>Returns the top <paramref name="n"/> stories from Hacker News "best" list ordered by score (descending).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<BestStoryDto>>> GetAsync(
        [FromQuery] int n,
        CancellationToken cancellationToken)
    {
        if (n <= 0 || n > 500)
            return BadRequest("Query parameter n must be between 1 and 500.");

        var result = await _service.GetBestStoriesAsync(n, cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }
}
