namespace XinjingDaily.Bot.Interface.Context;

/// <summary>
/// 待执行命令上下文存储空实现（v3 占位，待实现）
/// </summary>
[RegisterSingleton(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class PendingCommandStore : IPendingCommandStore
{
    /// <summary>
    /// 保存待执行命令上下文
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="context">待执行命令上下文</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>保存完成的任务</returns>
    public Task Save(long userId, global::XinjingDaily.Bot.Infrastructure.Context.PendingCommandContext context, CancellationToken ct = default)
    {
        // TODO: 待实现，将待执行命令上下文持久化到 Redis
        throw new NotImplementedException();
    }

    /// <summary>
    /// 获取待执行命令上下文
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>待执行命令上下文，不存在时返回 null</returns>
    public Task<global::XinjingDaily.Bot.Infrastructure.Context.PendingCommandContext?> Get(long userId, CancellationToken ct = default)
    {
        // TODO: 待实现，从 Redis 读取待执行命令上下文
        throw new NotImplementedException();
    }

    /// <summary>
    /// 移除待执行命令上下文
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>移除完成的任务</returns>
    public Task Remove(long userId, CancellationToken ct = default)
    {
        // TODO: 待实现，从 Redis 移除待执行命令上下文
        throw new NotImplementedException();
    }
}
