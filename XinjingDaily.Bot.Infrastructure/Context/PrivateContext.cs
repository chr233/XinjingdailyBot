namespace XinjingDaily.Bot.Infrastructure.Context;

/// <summary>
/// 私聊会话上下文（封装用户会话级 SessionContext 的惰性存储）
/// spec 会话隔离规则：私聊与群 A/群 B 的 SessionContext 各自独立
/// </summary>
public sealed class PrivateContext
{
    /// <summary>惰性存储</summary>
    public LazyContextStore Store { get; }

    /// <summary>是否存在待写回脏数据</summary>
    public bool IsDirty => Store.IsDirty;

    /// <summary>构造私聊上下文</summary>
    public PrivateContext(LazyContextStore store)
    {
        Store = store;
    }
}
