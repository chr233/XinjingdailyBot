using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Tasks;

/// <summary>
/// 每日榜单生成（v3 占位，每天 0 点）
/// </summary>
[Schedule("0 0 0 * * ?")]
public class RankingDailyTask(
    ILogger<RankingDailyTask> _logger,
    IServiceScopeFactory _scopeFactory)
{
    /// <summary>
    /// 定时执行：生成昨日每日榜单
    /// </summary>
    /// <param name="now">当前时间</param>
    /// <param name="ct">取消令牌</param>
    public async Task Execute(DateTime now, CancellationToken ct = default)
    {
        // TODO: 待 IRankingService.Generate 实现后真正生效，当前仅完成调度壳
        using var scope = _scopeFactory.CreateScope();
        var rankingService = scope.ServiceProvider.GetRequiredService<IRankingService>();
        var yesterdayEnd = now.Date;
        var yesterdayStart = yesterdayEnd.AddDays(-1);
        await rankingService.Generate(RankingType.Daily, yesterdayStart, yesterdayEnd, ct).ConfigureAwait(false);
        _logger.LogInformation("RankingDailyTask 已执行");
    }
}
