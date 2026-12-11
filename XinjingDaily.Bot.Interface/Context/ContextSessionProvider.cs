namespace XinjingDaily.Bot.Interface.Context;

/// <summary>
/// 上下文会话提供器空实现（v3 占位，待实现）
/// </summary>
[RegisterSingleton(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class ContextSessionProvider : IContextSessionProvider
{
    /// <summary>
    /// 解析当前会话标识
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>会话键</returns>
    public Task<string> ResolveSessionKey(long userId, CancellationToken ct = default)
    {
        // TODO: 待完善，当前仅按用户 ID 拼接会话键，后续应按实际会话规则解析
        return Task.FromResult($"user:{userId}");
    }

    /// <summary>
    /// 校验会话是否有效
    /// </summary>
    /// <param name="sessionKey">会话键</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>会话有效返回 true，否则返回 false</returns>
    public Task<bool> Validate(string sessionKey, CancellationToken ct = default)
    {
        // TODO: 待实现，当前恒返回 true，应校验会话键的真实有效性
        return Task.FromResult(true);
    }
}
