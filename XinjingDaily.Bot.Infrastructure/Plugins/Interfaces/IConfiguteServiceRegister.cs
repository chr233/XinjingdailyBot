using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

public interface IConfiguteServiceRegister : IPlugin
{

    public void OnServiceRegister(IServiceCollection serviceCollection, IConfiguration configuration);
}
