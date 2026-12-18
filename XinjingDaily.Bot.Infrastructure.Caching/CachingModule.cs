using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using XinjingDaily.Bot.Infrastructure.Caching.Configs;
using XinjingDaily.Bot.Infrastructure.Caching.Extensions;
using XinjingDaily.Bot.Infrastructure.Plugins;
using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.Infrastructure.Caching;

internal sealed class CachingModule : SystemPlugin, IServiceRegister, IConfigRegister
{
    public override string? Description => "缓存模块";

    public void OnServiceRegister(IServiceCollection serviceCollection)
    {
        serviceCollection.AddRedis();
    }

    public void OnConfigRegister(IServiceCollection serviceCollection, IConfigurationRoot configureRoot)
    {
        serviceCollection.Configure<RedisConfig>(configureRoot.GetSection("Redis"));
    }

    public override Task OnLoaded(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
