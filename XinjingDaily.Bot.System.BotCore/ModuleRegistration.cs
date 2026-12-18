using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.System.BotCore;

public static class ModuleRegistration
{
    public static IPlugin Create() => new BotCoreModule();
}