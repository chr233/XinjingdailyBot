using Microsoft.Extensions.DependencyInjection;
using XinjingDaily.Bot.Infrastructure.Logging.Extensions;
using XinjingDaily.Bot.Infrastructure.Plugins;
using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.Infrastructure.Logging;

internal sealed class LoggingModule : SystemPlugin, IServiceRegister
{
    public override string Description => "日志";

    public void OnServiceRegister(IServiceCollection serviceCollection)
    {
        serviceCollection.AddNLogEx();
    }

    public override Task OnLoaded(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
