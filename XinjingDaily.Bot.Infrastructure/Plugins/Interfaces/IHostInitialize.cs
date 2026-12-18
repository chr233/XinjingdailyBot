using Microsoft.Extensions.Hosting;

namespace XinjingDaily.Bot.Infrastructure.Plugins.Interfaces;

/// <summary>
/// 宿主初始化接口
/// </summary>
public interface IHostInitialize : IPlugin
{

    public Task OnHostInitialize(IHost host, CancellationToken cancellationToken = default);
}
