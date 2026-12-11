using Telegram.Bot.Types.Enums;
using XinjingDaily.Bot.Infrastructure.Context;

namespace XinjingDaily.Bot.IRepository.Context;

/// <summary>
/// Context Redis 仓储（spec 4.3 三级键空间）
/// <list type="bullet">
/// <item>UserContext：user:ctx:{userId}</item>
/// <item>ChatContext：chat:ctx:{chatType}:{chatId}</item>
/// <item>SessionContext：session:ctx:{userId}:{chatType}:{chatId}</item>
/// <item>命令级群上下文（兼容扩展）：chat:ctx:{chatId}:{command}</item>
/// </list>
/// 序列化走 JSON（IRedisRepository 泛型基座），写入时可选 TTL 过期策略
/// </summary>
public interface IContextRedisRepository
{
    #region UserContext（用户级）

    /// <summary>读取用户级上下文</summary>
    Task<ContextRedisDto?> GetUserContextAsync(int userId);

    /// <summary>写入用户级上下文</summary>
    Task<bool> SetUserContextAsync(int userId, ContextRedisDto dto, TimeSpan? expiry = null);

    /// <summary>删除用户级上下文</summary>
    Task<bool> DeleteUserContextAsync(int userId);

    #endregion

    #region ChatContext（群聊级）

    /// <summary>读取群聊级上下文</summary>
    Task<ContextRedisDto?> GetChatContextAsync(ChatType chatType, long chatId);

    /// <summary>写入群聊级上下文</summary>
    Task<bool> SetChatContextAsync(ChatType chatType, long chatId, ContextRedisDto dto, TimeSpan? expiry = null);

    /// <summary>删除群聊级上下文</summary>
    Task<bool> DeleteChatContextAsync(ChatType chatType, long chatId);

    #endregion

    #region SessionContext（用户会话级）

    /// <summary>读取用户会话级上下文</summary>
    Task<ContextRedisDto?> GetSessionContextAsync(int userId, ChatType chatType, long chatId);

    /// <summary>写入用户会话级上下文</summary>
    Task<bool> SetSessionContextAsync(int userId, ChatType chatType, long chatId, ContextRedisDto dto, TimeSpan? expiry = null);

    /// <summary>删除用户会话级上下文</summary>
    Task<bool> DeleteSessionContextAsync(int userId, ChatType chatType, long chatId);

    #endregion

    #region 命令级群上下文（兼容现有 GroupContext 按命令隔离）

    /// <summary>读取命令级群上下文</summary>
    Task<ContextRedisDto?> GetChatContextByCommandAsync(string command, long chatId);

    /// <summary>写入命令级群上下文</summary>
    Task<bool> SetChatContextByCommandAsync(string command, long chatId, ContextRedisDto dto, TimeSpan? expiry = null);

    /// <summary>删除命令级群上下文</summary>
    Task<bool> DeleteChatContextByCommandAsync(string command, long chatId);

    #endregion
}
