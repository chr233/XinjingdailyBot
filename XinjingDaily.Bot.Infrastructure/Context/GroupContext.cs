namespace XinjingDaily.Bot.Infrastructure.Context;

/// <summary>
/// 群聊会话上下文（封装用户会话级 SessionContext + 命令级群上下文两份惰性存储）
/// spec 会话隔离规则：群 A/群 B 的 SessionContext 各自独立
/// </summary>
public sealed class GroupContext
{
    /// <summary>用户会话级存储（session:ctx）</summary>
    public LazyContextStore UserStore { get; }

    /// <summary>命令级群上下文存储（chat:ctx 命令隔离）</summary>
    public LazyContextStore ChatStore { get; }

    /// <summary>用户会话级是否有待写回脏数据</summary>
    public bool IsUserDirty => UserStore.IsDirty;

    /// <summary>命令级群上下文是否有待写回脏数据</summary>
    public bool IsChatDirty => ChatStore.IsDirty;

    /// <summary>构造群聊上下文</summary>
    public GroupContext(LazyContextStore userStore, LazyContextStore chatStore)
    {
        UserStore = userStore;
        ChatStore = chatStore;
    }
}
