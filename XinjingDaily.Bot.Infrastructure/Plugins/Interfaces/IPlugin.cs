namespace XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

public interface IPlugin
{
    public string? Description { get; }

    public Task OnLoaded(CancellationToken cancellationToken = default);
}
