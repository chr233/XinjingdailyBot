using XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

namespace XinjingDaily.Bot.App.Loader;

public sealed class ModuleLoader(IReadOnlyList<IPlugin> modules)
{
    public IReadOnlyList<IPlugin> Modules => modules;

    /// <summary>阶段一：配置绑定。必须在 builder.Build() 之前调用。</summary>
    public void Configure(IServiceCollection services, IConfigurationRoot configureRoot)
    {
        foreach (var module in modules)
        {
            if (module is IConfigRegister register)
            {
                register.OnConfigRegister(services, configureRoot);
            }
        }
    }

    /// <summary>阶段二：服务注册。必须在 builder.Build() 之前调用。</summary>
    public void RegisterServices(IServiceCollection services)
    {
        foreach (var module in modules)
        {
            if (module is IServiceRegister register)
            {
                register.OnServiceRegister(services);
            }


        }
    }

    public void RegisterConfigureServices(IServiceCollection services, IConfigurationRoot configureRoot)
    {
        foreach (var module in modules)
        {
            if (module is IConfiguteServiceRegister register)
            {
                register.OnServiceRegister(services, configureRoot);
            }
        }
    }

    /// <summary>阶段三：宿主启动后初始化，并输出加载摘要。</summary>
    public async Task InitializeAsync(IHost host, CancellationToken cancellationToken = default)
    {
        foreach (var module in modules)
        {
            if (module is IHostInitialize initialize)
            {
                await initialize.OnHostInitialize(host, cancellationToken).ConfigureAwait(false);
            }
        }

        var logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger<ModuleLoader>();

        foreach (var module in modules)
        {
            logger.LogInformation("开始加载 {0}", module.GetType());
            await module.OnLoaded(cancellationToken).ConfigureAwait(false);
            logger.LogDebug("加载成功");
        }

        logger.LogInformation("已加载 {Count} 个内置模块: {Modules}",
            modules.Count, string.Join(" → ", modules.Select(m => m.GetType())));
    }
}