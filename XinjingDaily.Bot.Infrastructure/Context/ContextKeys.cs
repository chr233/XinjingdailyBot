using Telegram.Bot.Types.Enums;

namespace XinjingDaily.Bot.Infrastructure.Context;

/// <summary>
/// Context Redis Key 构造器（spec 4.3 三级键空间）
/// <list type="bullet">
/// <item>UserContext：user:ctx:{userId}</item>
/// <item>ChatContext：chat:ctx:{chatType}:{chatId}</item>
/// <item>SessionContext：session:ctx:{userId}:{chatType}:{chatId}</item>
/// <item>命令级群上下文（兼容扩展）：chat:ctx:{chatId}:{command}</item>
/// </list>
/// </summary>
public static class ContextKeys
{
    /// <summary>用户级上下文键</summary>
    public static string UserContextKey(int userId) => $"user:ctx:{userId}";

    /// <summary>群聊级上下文键</summary>
    public static string ChatContextKey(ChatType chatType, long chatId) => $"chat:ctx:{(int)chatType}:{chatId}";

    /// <summary>用户会话级上下文键</summary>
    public static string SessionContextKey(int userId, ChatType chatType, long chatId) => $"session:ctx:{userId}:{(int)chatType}:{chatId}";

    /// <summary>命令级群上下文键（现有 GroupContext 按命令隔离的兼容键）</summary>
    public static string ChatContextByCommandKey(string command, long chatId) => $"chat:ctx:{chatId}:{command}";
}
