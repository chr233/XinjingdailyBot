using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using XinjingDaily.Bot.Infrastructure.Data.Extensions;
using XinjingDaily.Bot.Infrastructure.Plugins;
using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;
using XinjingDaily.Bot.System.WebApi.Configs;

namespace XinjingDaily.Bot.System.WebApi;

internal sealed class WebApiModule : SystemPlugin, IServiceRegister, IConfigRegister
{
    public override string Description => "Web API";

    public void OnServiceRegister(IServiceCollection serviceCollection)
    {
        serviceCollection.AddSqlSugarSetup();
    }

    public void OnConfigRegister(IServiceCollection serviceCollection, IConfigurationRoot configureRoot)
    {
        serviceCollection.Configure<ApiConfig>(configureRoot.GetSection("Api"));
    }

    public override Task OnLoaded(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
