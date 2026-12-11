namespace XinjingDaily.Bot.Interface.Context;

/// <summary>
/// 待执行命令上下文存储（v3 基础设施内核）
/// </summary>
public interface IPendingCommandStore
{
    /// <summary>
    /// 保存待执行命令上下文
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="context">待执行命令上下文</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>保存完成的任务</returns>
    Task Save(long userId, global::XinjingDaily.Bot.Infrastructure.Context.PendingCommandContext context, CancellationToken ct = default);

    /// <summary>
    /// 获取待执行命令上下文
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>待执行命令上下文，不存在时返回 null</returns>
    Task<global::XinjingDaily.Bot.Infrastructure.Context.PendingCommandContext?> Get(long userId, CancellationToken ct = default);

    /// <summary>
    /// 移除待执行命令上下文
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>移除完成的任务</returns>
    Task Remove(long userId, CancellationToken ct = default);
}
