using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.System.ScheduleJob;

public static class ModuleRegistration
{
    public static IPlugin Create() => new ScheduleModule();
}