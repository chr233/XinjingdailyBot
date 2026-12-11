using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Tasks;

/// <summary>
/// 广告轮播检查（v3 占位，每 5 分钟）
/// </summary>
[Schedule("*/5 * * * *")]
public class AdRotationTask(
    ILogger<AdRotationTask> _logger,
    IServiceScopeFactory _scopeFactory)
{
    /// <summary>
    /// 定时执行：检查广告计划轮播与生效状态
    /// </summary>
    /// <param name="now">当前时间</param>
    /// <param name="ct">取消令牌</param>
    public async Task Execute(DateTime now, CancellationToken ct = default)
    {
        // TODO: 待 IAdService.GetActivePlans 实现后真正生效，当前仅完成调度壳
        using var scope = _scopeFactory.CreateScope();
        var adService = scope.ServiceProvider.GetRequiredService<IAdService>();
        var plans = await adService.GetActivePlans(now, ct).ConfigureAwait(false);
        _logger.LogInformation("AdRotationTask 已执行，当前生效广告 {count} 个", plans.Count);
    }
}
