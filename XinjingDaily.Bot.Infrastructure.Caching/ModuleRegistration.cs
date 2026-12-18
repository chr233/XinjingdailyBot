using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.Infrastructure.Caching;

public static class ModuleRegistration
{
    public static IPlugin Create() => new CachingModule();
}