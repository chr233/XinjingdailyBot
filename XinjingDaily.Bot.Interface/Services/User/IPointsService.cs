using XinjingDaily.Bot.Entry.Entries.Users;

namespace XinjingDaily.Bot.Interface.Services;

/// <summary>
/// 积分服务（v3 用户域，对应设计文档 4.1 用户域积分部分）
/// </summary>
public interface IPointsService
{
    /// <summary>
    /// 增加积分并触发积分流水与积分变动事件（UserPointsChanged）
    /// </summary>
    /// <param name="user">目标用户实体</param>
    /// <param name="delta">积分增量（可为负）</param>
    /// <param name="reason">变动原因说明</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    Task AddPoints(UserInfo user, int delta, string reason, CancellationToken ct = default);

    /// <summary>
    /// 分页查询用户积分流水
    /// </summary>
    /// <param name="userId">用户主键</param>
    /// <param name="page">页码（从 1 开始）</param>
    /// <param name="size">每页条数</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>积分流水列表</returns>
    Task<IReadOnlyList<PointsLog>> GetPointsLogs(long userId, int page, int size, CancellationToken ct = default);
}
