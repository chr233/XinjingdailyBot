namespace XinjingDaily.Bot.Interface.Context;

/// <summary>
/// 投稿上下文存储空实现（v3 占位，待实现）
/// </summary>
[RegisterSingleton(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class PostContextStore : IPostContextStore
{
    /// <summary>
    /// 保存投稿上下文
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="context">投稿上下文</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>保存完成的任务</returns>
    public Task Save(long userId, global::XinjingDaily.Bot.Infrastructure.Context.PostContext context, CancellationToken ct = default)
    {
        // TODO: 待实现，将投稿上下文持久化到 Redis
        throw new NotImplementedException();
    }

    /// <summary>
    /// 获取投稿上下文
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>投稿上下文，不存在时返回 null</returns>
    public Task<global::XinjingDaily.Bot.Infrastructure.Context.PostContext?> Get(long userId, CancellationToken ct = default)
    {
        // TODO: 待实现，从 Redis 读取投稿上下文
        throw new NotImplementedException();
    }

    /// <summary>
    /// 移除投稿上下文
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>移除完成的任务</returns>
    public Task Remove(long userId, CancellationToken ct = default)
    {
        // TODO: 待实现，从 Redis 移除投稿上下文
        throw new NotImplementedException();
    }
}
