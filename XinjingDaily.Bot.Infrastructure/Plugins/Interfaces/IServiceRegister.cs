using Microsoft.Extensions.DependencyInjection;

namespace XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

public interface IServiceRegister : IPlugin
{

    public void OnServiceRegister(IServiceCollection serviceCollection);
}
