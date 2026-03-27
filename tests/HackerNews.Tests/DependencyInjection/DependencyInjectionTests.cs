using HackerNews.Application;
using HackerNews.Application.Services;
using HackerNews.Domain.Repositories;
using HackerNews.Infrastructure;
using HackerNews.Infrastructure.Clients;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace HackerNews.Tests.DependencyInjection;

public sealed class DependencyInjectionTests
{
    [Fact]
    public void AddApplication_RegistersBestStoriesService()
    {
        var services = new ServiceCollection();
        services.AddScoped(_ => Mock.Of<IHackerNewsRepository>());
        services.AddApplication();

        var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IBestStoriesService>();

        Assert.IsType<BestStoriesService>(service);
    }

    [Fact]
    public void AddHackerNewsInfrastructure_RegistersRepositoryAndApiClient()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{HackerNewsOptions.SectionName}:BaseUrl"] = "https://hacker-news.firebaseio.com/v0/",
                [$"{HackerNewsOptions.SectionName}:CacheDurationSeconds"] = "120",
            })
            .Build();

        services.AddSingleton<IConfiguration>(configuration);
        services.AddHackerNewsInfrastructure(configuration);

        var provider = services.BuildServiceProvider();
        var repo = provider.GetRequiredService<IHackerNewsRepository>();
        var apiClient = provider.GetRequiredService<IHackerNewsApiClient>();

        Assert.NotNull(repo);
        Assert.NotNull(apiClient);
    }
}
