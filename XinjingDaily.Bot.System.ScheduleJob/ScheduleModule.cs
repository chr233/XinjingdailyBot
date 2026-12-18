using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using XinjingDaily.Bot.Infrastructure.Plugins;
using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;
using XinjingDaily.Bot.System.ScheduleJob.Configs;
using XinjingDaily.Bot.System.ScheduleJob.Extensions;

namespace XinjingDaily.Bot.System.ScheduleJob;

internal sealed class ScheduleModule : SystemPlugin, IConfiguteServiceRegister, IConfigRegister
{
    public override string Description => "定时任务";

    public void OnServiceRegister(IServiceCollection serviceCollection, IConfiguration configuration)
    {
        serviceCollection.AddQuartzSetup(configuration);
    }

    public void OnConfigRegister(IServiceCollection serviceCollection, IConfigurationRoot configureRoot)
    {
        serviceCollection.Configure<ScheduleConfig>(configureRoot.GetSection("Schedule"));
    }

    public override Task OnLoaded(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
