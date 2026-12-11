using Telegram.Bot.Types.Enums;
using XinjingDaily.Bot.Infrastructure.Context;
using XinjingDaily.Bot.IRepository.Context;
using XinjingDaily.Bot.IRepository.Redis;

namespace XinjingDaily.Bot.Repository.Context;

/// <summary>
/// Context Redis 仓储实现（spec 4.3 三级键空间，基于 IRedisRepository 泛型基座）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class ContextRedisRepository(IRedisRepository _redis) : IContextRedisRepository
{
    /// <summary>默认 TTL：用户/群上下文 1 小时，会话上下文 30 分钟</summary>
    private static readonly TimeSpan UserChatDefaultExpiry = TimeSpan.FromHours(1);

    /// <summary>会话上下文默认 TTL（与投稿超时一致）</summary>
    private static readonly TimeSpan SessionDefaultExpiry = TimeSpan.FromMinutes(30);

    #region UserContext（用户级）

    /// <inheritdoc />
    public async Task<ContextRedisDto?> GetUserContextAsync(int userId)
    {
        var dto = await _redis.GetAsync<ContextRedisDto>(ContextKeys.UserContextKey(userId)).ConfigureAwait(false);
        return dto is null ? null : Normalize(dto, ContextType.User, userId);
    }

    /// <inheritdoc />
    public async Task<bool> SetUserContextAsync(int userId, ContextRedisDto dto, TimeSpan? expiry = null)
    {
        return await _redis.SetAsync(ContextKeys.UserContextKey(userId), dto, expiry ?? UserChatDefaultExpiry).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteUserContextAsync(int userId)
    {
        return await _redis.DeleteAsync(ContextKeys.UserContextKey(userId)).ConfigureAwait(false);
    }

    #endregion

    #region ChatContext（群聊级）

    /// <inheritdoc />
    public async Task<ContextRedisDto?> GetChatContextAsync(ChatType chatType, long chatId)
    {
        var dto = await _redis.GetAsync<ContextRedisDto>(ContextKeys.ChatContextKey(chatType, chatId)).ConfigureAwait(false);
        return dto is null ? null : Normalize(dto, ContextType.Chat, chatId);
    }

    /// <inheritdoc />
    public async Task<bool> SetChatContextAsync(ChatType chatType, long chatId, ContextRedisDto dto, TimeSpan? expiry = null)
    {
        return await _redis.SetAsync(ContextKeys.ChatContextKey(chatType, chatId), dto, expiry ?? UserChatDefaultExpiry).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteChatContextAsync(ChatType chatType, long chatId)
    {
        return await _redis.DeleteAsync(ContextKeys.ChatContextKey(chatType, chatId)).ConfigureAwait(false);
    }

    #endregion

    #region SessionContext（用户会话级）

    /// <inheritdoc />
    public async Task<ContextRedisDto?> GetSessionContextAsync(int userId, ChatType chatType, long chatId)
    {
        var dto = await _redis.GetAsync<ContextRedisDto>(ContextKeys.SessionContextKey(userId, chatType, chatId)).ConfigureAwait(false);
        return dto is null ? null : Normalize(dto, ContextType.Session, chatId);
    }

    /// <inheritdoc />
    public async Task<bool> SetSessionContextAsync(int userId, ChatType chatType, long chatId, ContextRedisDto dto, TimeSpan? expiry = null)
    {
        return await _redis.SetAsync(ContextKeys.SessionContextKey(userId, chatType, chatId), dto, expiry ?? SessionDefaultExpiry).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteSessionContextAsync(int userId, ChatType chatType, long chatId)
    {
        return await _redis.DeleteAsync(ContextKeys.SessionContextKey(userId, chatType, chatId)).ConfigureAwait(false);
    }

    #endregion

    #region 命令级群上下文（兼容现有 GroupContext 按命令隔离）

    /// <inheritdoc />
    public async Task<ContextRedisDto?> GetChatContextByCommandAsync(string command, long chatId)
    {
        var dto = await _redis.GetAsync<ContextRedisDto>(ContextKeys.ChatContextByCommandKey(command, chatId)).ConfigureAwait(false);
        return dto is null ? null : Normalize(dto, ContextType.Chat, chatId);
    }

    /// <inheritdoc />
    public async Task<bool> SetChatContextByCommandAsync(string command, long chatId, ContextRedisDto dto, TimeSpan? expiry = null)
    {
        return await _redis.SetAsync(ContextKeys.ChatContextByCommandKey(command, chatId), dto, expiry ?? UserChatDefaultExpiry).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteChatContextByCommandAsync(string command, long chatId)
    {
        return await _redis.DeleteAsync(ContextKeys.ChatContextByCommandKey(command, chatId)).ConfigureAwait(false);
    }

    #endregion

    /// <summary>
    /// 归一化读回数据：补齐类型与归属键字段，避免旧 JSON 缺字段导致模型还原异常
    /// </summary>
    private static ContextRedisDto Normalize(ContextRedisDto dto, ContextType type, long chatId)
    {
        dto.Type = type;
        if (dto.ChatId == 0)
        {
            dto.ChatId = chatId;
        }
        return dto;
    }
}
