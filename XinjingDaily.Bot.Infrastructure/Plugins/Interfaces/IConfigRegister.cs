using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

public interface IConfigRegister : IPlugin
{

    public void OnConfigRegister(IServiceCollection serviceCollection, IConfigurationRoot configureRoot);
}
