using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using XinjingDaily.Bot.Infrastructure.Network.Configs;
using XinjingDaily.Bot.Infrastructure.Networking.Extensions;
using XinjingDaily.Bot.Infrastructure.Plugins;
using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.Infrastructure.Networking;

internal sealed class NetworkingModule : SystemPlugin, IServiceRegister, IConfigRegister
{
    public override string Description => "网络核心";

    public void OnServiceRegister(IServiceCollection serviceCollection)
    {
        serviceCollection.AddHttpClients();
    }

    public void OnConfigRegister(IServiceCollection serviceCollection, IConfigurationRoot configureRoot)
    {
        serviceCollection.Configure<NetworkConfig>(configureRoot.GetSection("Networks"));
    }

    public override Task OnLoaded(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
