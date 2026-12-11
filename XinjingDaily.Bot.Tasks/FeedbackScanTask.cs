using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Tasks;

/// <summary>
/// 反馈扫描（v3 占位，每小时）
/// </summary>
[Schedule("0 * * * *")]
public class FeedbackScanTask(
    ILogger<FeedbackScanTask> _logger,
    IServiceScopeFactory _scopeFactory)
{
    /// <summary>
    /// 定时执行：扫描并处理用户反馈
    /// </summary>
    /// <param name="now">当前时间</param>
    /// <param name="ct">取消令牌</param>
    public async Task Execute(DateTime now, CancellationToken ct = default)
    {
        // TODO: 待 IFeedbackService.Scan 实现后真正生效，当前仅完成调度壳
        using var scope = _scopeFactory.CreateScope();
        var feedbackService = scope.ServiceProvider.GetRequiredService<IFeedbackService>();
        await feedbackService.Scan(now, ct).ConfigureAwait(false);
        _logger.LogInformation("FeedbackScanTask 已执行");
    }
}
