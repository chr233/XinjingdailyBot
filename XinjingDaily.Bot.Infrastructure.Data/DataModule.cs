using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using XinjingDaily.Bot.Infrastructure.Data.Configs;
using XinjingDaily.Bot.Infrastructure.Data.Extensions;
using XinjingDaily.Bot.Infrastructure.Plugins;
using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.Infrastructure.Data;

internal sealed class DataModule : SystemPlugin, IServiceRegister, IConfigRegister
{
    public override string Description => "数据库";

    public void OnServiceRegister(IServiceCollection serviceCollection)
    {
        serviceCollection.AddSqlSugarSetup();
    }

    public void OnConfigRegister(IServiceCollection serviceCollection, IConfigurationRoot configureRoot)
    {
        serviceCollection.Configure<DatabaseConfig>(configureRoot.GetSection("Database"));
    }

    public override Task OnLoaded(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
