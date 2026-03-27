using HackerNews.Domain.Repositories;
using HackerNews.Infrastructure.Clients;
using HackerNews.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HackerNews.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddHackerNewsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMemoryCache();
        services.Configure<HackerNewsOptions>(configuration.GetSection(HackerNewsOptions.SectionName));

        services.AddHttpClient<IHackerNewsApiClient, HackerNewsApiClient>((sp, client) =>
            {
                var opts = sp.GetRequiredService<IOptions<HackerNewsOptions>>().Value;
                var baseUrl = opts.BaseUrl.TrimEnd('/') + "/";
                client.BaseAddress = new Uri(baseUrl);
            })
            .AddStandardResilienceHandler();

        services.AddScoped<IHackerNewsRepository, HackerNewsRepository>();

        return services;
    }
}
