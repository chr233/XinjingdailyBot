using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Tasks;

/// <summary>
/// 频道健康检查（v3 占位，每 10 分钟）
/// </summary>
[Schedule("*/10 * * * *")]
public class ChannelHealthTask(
    ILogger<ChannelHealthTask> _logger,
    IServiceScopeFactory _scopeFactory)
{
    /// <summary>
    /// 定时执行：检查频道健康状态
    /// </summary>
    /// <param name="now">当前时间</param>
    /// <param name="ct">取消令牌</param>
    public async Task Execute(DateTime now, CancellationToken ct = default)
    {
        // TODO: 待 IChannelService.GetAll 实现后真正生效，当前仅完成调度壳
        using var scope = _scopeFactory.CreateScope();
        var channelService = scope.ServiceProvider.GetRequiredService<IChannelService>();
        var channels = await channelService.GetAll(ct).ConfigureAwait(false);
        _logger.LogInformation("ChannelHealthTask 已执行，频道数 {count}", channels.Count);
    }
}
