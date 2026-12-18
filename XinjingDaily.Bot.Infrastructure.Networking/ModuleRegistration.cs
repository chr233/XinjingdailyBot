using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.Infrastructure.Networking;

public static class ModuleRegistration
{
    public static IPlugin Create() => new NetworkingModule();
}