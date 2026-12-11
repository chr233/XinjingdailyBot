namespace XinjingDaily.Bot.Infrastructure.Context;

/// <summary>
/// Context 数据类型（对应 spec 4.3 三级键空间）
/// </summary>
public enum ContextType
{
    /// <summary>用户级上下文 user:ctx</summary>
    User = 0,

    /// <summary>群聊级上下文 chat:ctx</summary>
    Chat = 1,

    /// <summary>用户会话级上下文 session:ctx</summary>
    Session = 2,
}
