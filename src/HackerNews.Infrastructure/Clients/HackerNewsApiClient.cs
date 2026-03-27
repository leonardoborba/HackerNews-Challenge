using System.Net;
using System.Text.Json;

namespace HackerNews.Infrastructure.Clients;

public sealed class HackerNewsApiClient : IHackerNewsApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly HttpClient _httpClient;

    public HackerNewsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("beststories.json", cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        var ids = await JsonSerializer.DeserializeAsync<List<int>>(stream, JsonOptions, cancellationToken).ConfigureAwait(false);
        return ids ?? [];
    }

    public async Task<HackerNewsItemWire?> GetItemAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"item/{id}.json", cancellationToken).ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        var text = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(text))
            return null;

        return JsonSerializer.Deserialize<HackerNewsItemWire>(text, JsonOptions);
    }
}
