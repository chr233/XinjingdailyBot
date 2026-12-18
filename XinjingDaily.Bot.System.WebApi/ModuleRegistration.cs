using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.System.WebApi;

public static class ModuleRegistration
{
    public static IPlugin Create() => new WebApiModule();
}