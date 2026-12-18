using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using XinjingDaily.Bot.Infrastructure.Data.Extensions;
using XinjingDaily.Bot.Infrastructure.Plugins;
using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;
using XinjingDaily.Bot.System.BotCore.Configs;

namespace XinjingDaily.Bot.System.BotCore;

internal sealed class BotCoreModule : SystemPlugin, IServiceRegister, IConfigRegister
{
    public override string Description => "机器人核心";

    public void OnServiceRegister(IServiceCollection serviceCollection)
    {
        serviceCollection.AddSqlSugarSetup();
    }

    public void OnConfigRegister(IServiceCollection serviceCollection, IConfigurationRoot configureRoot)
    {
        serviceCollection.Configure<Dictionary<string, BotConfig>>(configureRoot.GetSection("Bots"));
    }

    public override Task OnLoaded(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
