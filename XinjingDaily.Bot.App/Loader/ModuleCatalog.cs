using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;
using BotCoreModule = XinjingDaily.Bot.System.BotCore.ModuleRegistration;
using CachingModule = XinjingDaily.Bot.Infrastructure.Caching.ModuleRegistration;
using DataModule = XinjingDaily.Bot.Infrastructure.Data.ModuleRegistration;
using LoggingModule = XinjingDaily.Bot.Infrastructure.Logging.ModuleRegistration;
using NetworkingModule = XinjingDaily.Bot.Infrastructure.Networking.ModuleRegistration;
using UserModule = XinjingDaily.Bot.Feature.User.ModuleRegistration;
using WebApiModule = XinjingDaily.Bot.System.WebApi.ModuleRegistration;


namespace XinjingDaily.Bot.App.Loader;

public static class ModuleCatalog
{
    // 顺序即启动顺序，禁止随意调整
    public static IReadOnlyList<IPlugin> BuiltIn { get; } =
    [
        LoggingModule.Create(),    // NLog

        DataModule.Create(),       // SqlSugar
        CachingModule.Create(),    // Redis
        NetworkingModule.Create(), // HttpClient 工厂

        WebApiModule.Create(),     // Kestrel/Swagger，Feature.User 依赖它的 ApiConfig

        BotCoreModule.Create(),    // Telegram client

        UserModule.Create(),  // 业务
    ];
}
