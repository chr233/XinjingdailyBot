using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Tasks;

/// <summary>
/// 用户排名同步（v3 占位，每小时）
/// </summary>
[Schedule("0 * * * *")]
public class UserRankSyncTask(
    ILogger<UserRankSyncTask> _logger,
    IServiceScopeFactory _scopeFactory)
{
    /// <summary>
    /// 定时执行：同步用户排名（当前按小时段生成占位）
    /// </summary>
    /// <param name="now">当前时间</param>
    /// <param name="ct">取消令牌</param>
    public async Task Execute(DateTime now, CancellationToken ct = default)
    {
        // TODO: 改用正确的用户排名同步口径（当前以 Daily 类型按小时段生成属占位逻辑）
        using var scope = _scopeFactory.CreateScope();
        var rankingService = scope.ServiceProvider.GetRequiredService<IRankingService>();
        var hourEnd = now;
        var hourStart = now.AddHours(-1);
        await rankingService.Generate(RankingType.Daily, hourStart, hourEnd, ct).ConfigureAwait(false);
        _logger.LogInformation("UserRankSyncTask 已执行");
    }
}
