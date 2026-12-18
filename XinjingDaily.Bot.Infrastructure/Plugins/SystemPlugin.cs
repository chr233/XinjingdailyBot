using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.Infrastructure.Plugins;

internal abstract class SystemPlugin : IPlugin
{
    public abstract string? Description { get; }

    public abstract Task OnLoaded(CancellationToken cancellationToken = default);
}
