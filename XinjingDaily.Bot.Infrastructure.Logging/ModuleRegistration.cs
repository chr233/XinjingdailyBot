using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.Infrastructure.Logging;

public static class ModuleRegistration
{
    public static IPlugin Create() => new LoggingModule();
}