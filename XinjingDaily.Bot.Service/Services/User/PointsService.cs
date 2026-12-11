using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Service.Services;

/// <summary>
/// 积分服务空实现（v3 占位，待实现）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class PointsService : IPointsService
{
    /// <summary>
    /// 增加积分并触发积分流水与积分变动事件（UserPointsChanged）
    /// </summary>
    /// <param name="user">目标用户实体</param>
    /// <param name="delta">积分增量（可为负）</param>
    /// <param name="reason">变动原因说明</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    public Task AddPoints(UserInfo user, int delta, string reason, CancellationToken ct = default)
    {
        // TODO: 待实现——增加积分并写积分流水、触发积分变动事件
        throw new NotImplementedException();
    }

    /// <summary>
    /// 分页查询用户积分流水
    /// </summary>
    /// <param name="userId">用户主键</param>
    /// <param name="page">页码（从 1 开始）</param>
    /// <param name="size">每页条数</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>积分流水列表</returns>
    public Task<IReadOnlyList<PointsLog>> GetPointsLogs(long userId, int page, int size, CancellationToken ct = default)
    {
        // TODO: 待实现——分页查询积分流水
        throw new NotImplementedException();
    }
}
