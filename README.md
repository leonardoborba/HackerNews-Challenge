# Hacker News — Best Stories API

ASP.NET Core 8 REST API that returns the top **n** stories from the Hacker News “best stories” feed, ordered by **score** (descending). Data is read from the public Firebase API documented at [Hacker News API](https://github.com/HackerNews/API).

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

This repository includes a root `[NuGet.Config](NuGet.Config)` that uses **nuget.org** only.

## How to run

```bash
dotnet restore
dotnet run --project src/HackerNews.Api
```

- HTTP: `http://localhost:5164` (see `Properties/launchSettings.json` for ports)
- Swagger UI (Development): `/swagger`

### Example

```http
GET /api/best-stories?n=10
```

Query parameter `n` must be between **1** and **500**.

## Response shape


| Property       | Source                                       |
| -------------- | -------------------------------------------- |
| `title`        | `title`                                      |
| `uri`          | `url` (may be `null` for some story types)   |
| `postedBy`     | `by`                                         |
| `time`         | Unix `time` (seconds) → ISO 8601 with offset |
| `score`        | `score`                                      |
| `commentCount` | `descendants` (total comments in the thread) |


## Assumptions

- `**commentCount`** uses the official `**descendants`** field on story items. It is the total number of comments in the thread (including nested replies). Traversing `kids` recursively would require one HTTP call per comment node and is unsuitable for a simple count or for protecting the upstream API.
- Only items with `type` **story** are included in the ranking.
- `beststories.json` IDs are loaded, each `item/{id}.json` is fetched (with bounded parallelism), then results are sorted by `score` and the top `n` are returned.

## Caching and resilience

- `**IMemoryCache`** (in `HackerNewsRepository`): caches `beststories.json` and each `item/{id}.json` for a configurable duration (default **180** seconds in `[appsettings.json](src/HackerNews.Api/appsettings.json)`).
- `**HackerNewsApiClient`**: typed `HttpClient` without cache (wire calls only).
- `**AddStandardResilienceHandler`**: retries/backoff for transient HTTP failures toward Hacker News (applied to the API client).
- **Inbound rate limiting**: fixed window (100 requests / minute per client IP) to protect this API.

## Solution layout (Clean Architecture,)


| Project                     | Role                                                                                                         |
| --------------------------- | ------------------------------------------------------------------------------------------------------------ |
| `HackerNews.Domain`         | `IHackerNewsRepository`, `HackerNewsItem`                                                                    |
| `HackerNews.Application`    | `IBestStoriesService`, orchestration and mapping to `BestStoryDto`                                           |
| `HackerNews.Infrastructure` | `IHackerNewsApiClient` / `HackerNewsApiClient` (HTTP), `HackerNewsRepository` (cache + mapping), options, DI |
| `HackerNews.Api`            | Controllers, pipeline, configuration                                                                         |


## License

Sample / coding exercise.