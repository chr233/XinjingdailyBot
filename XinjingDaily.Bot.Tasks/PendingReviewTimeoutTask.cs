using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Tasks;

/// <summary>
/// 审核超时提醒（v3 占位，每 30 分钟）
/// </summary>
[Schedule("*/30 * * * *")]
public class PendingReviewTimeoutTask(
    ILogger<PendingReviewTimeoutTask> _logger,
    IServiceScopeFactory _scopeFactory)
{
    /// <summary>
    /// 定时执行：提醒超时未审核的投稿
    /// </summary>
    /// <param name="now">当前时间</param>
    /// <param name="ct">取消令牌</param>
    public async Task Execute(DateTime now, CancellationToken ct = default)
    {
        // TODO: 待 IReviewService.RemindTimeout 实现后真正生效，当前仅完成调度壳
        using var scope = _scopeFactory.CreateScope();
        var reviewService = scope.ServiceProvider.GetRequiredService<IReviewService>();
        await reviewService.RemindTimeout(ct).ConfigureAwait(false);
        _logger.LogInformation("PendingReviewTimeoutTask 已执行");
    }
}
