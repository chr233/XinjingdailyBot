using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.Infrastructure.Data;

public static class ModuleRegistration
{
    public static IPlugin Create() => new DataModule();
}