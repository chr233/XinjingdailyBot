namespace XinjingDaily.Bot.Interface.Context;

/// <summary>
/// 上下文会话提供器（v3 基础设施内核，负责解析会话标识）
/// </summary>
public interface IContextSessionProvider
{
    /// <summary>
    /// 解析当前会话标识
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>会话键</returns>
    Task<string> ResolveSessionKey(long userId, CancellationToken ct = default);

    /// <summary>
    /// 校验会话是否有效
    /// </summary>
    /// <param name="sessionKey">会话键</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>会话有效返回 true，否则返回 false</returns>
    Task<bool> Validate(string sessionKey, CancellationToken ct = default);
}
