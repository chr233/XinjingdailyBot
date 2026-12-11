using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Telegram.Bot.Types.Enums;
using XinjingDaily.Bot.Entry.Cache;
using XinjingDaily.Bot.Entry.Entries.Context;
using XinjingDaily.Bot.Infrastructure.Cache;
using XinjingDaily.Bot.Infrastructure.Context;
using XinjingDaily.Bot.Interface.Context;
using XinjingDaily.Bot.IRepository.Context;
using XinjingDaily.Bot.IRepository.Redis;

namespace XinjingDaily.Bot.Service.Bot.Context;

/// <summary>
/// 上下文服务（v3 三级键空间：user/chat/session），承载投稿 Context 与命令多步参数收集
/// </summary>
[RegisterSingleton(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class ContextService : IContextService
{
    private readonly ILogger<ContextService> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public ContextService(
        ILogger<ContextService> logger,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    // 注：以下 v2 懒加载上下文 API 已被 spec 4.3 三级键空间取代，v3 重构后废弃，暂时注释保留参考
    //public PrivateContext CreatePrivateContext(int userId, long chatId)
    //{
    //    var store = new LazyContextStore(() => LoadSessionDtoAsync(userId, ChatType.Private, chatId));
    //    return new PrivateContext(store);
    //}

    //public GroupContext CreateGroupContext(int userId, long chatId, string command)
    //{
    //    var userStore = new LazyContextStore(() => LoadSessionDtoAsync(userId, ChatType.Group, chatId));
    //    var chatStore = new LazyContextStore(() => LoadChatByCommandDtoAsync(command, chatId));
    //    return new GroupContext(userStore, chatStore);
    //}

    private async Task<ContextRedisDto> LoadSessionDtoAsync(int userId, ChatType chatType, long chatId)
    {
        using var scope = _scopeFactory.CreateScope();
        var services = scope.ServiceProvider;
        var redis = services.GetRequiredService<IContextRedisRepository>();
        var userCtxRepo = services.GetRequiredService<IUserContextRepository>();

        var dto = await redis.GetSessionContextAsync(userId, chatType, chatId).ConfigureAwait(false);
        if (dto is not null) return dto;

        var entry = await userCtxRepo.QueryAsync(userId, chatId).ConfigureAwait(false);
        if (entry is not null)
        {
            return new ContextRedisDto {
                Type = ContextType.Session,
                DbId = entry.Id,
                UserId = entry.UserId,
                ChatType = (int)chatType,
                ChatId = entry.ChatId,
                Mode = entry.Mode ?? string.Empty,
                Data = TryDeserializeData(entry.DataJson)
            };
        }

        return new ContextRedisDto {
            Type = ContextType.Session,
            UserId = userId,
            ChatType = (int)chatType,
            ChatId = chatId
        };
    }

    private async Task<ContextRedisDto> LoadChatByCommandDtoAsync(string command, long chatId)
    {
        using var scope = _scopeFactory.CreateScope();
        var services = scope.ServiceProvider;
        var redis = services.GetRequiredService<IContextRedisRepository>();
        var chatCtxRepo = services.GetRequiredService<IChatContextRepository>();

        var dto = await redis.GetChatContextByCommandAsync(command, chatId).ConfigureAwait(false);
        if (dto is not null) return dto;

        var entry = await chatCtxRepo.QueryAsync(command, chatId).ConfigureAwait(false);
        if (entry is not null)
        {
            return new ContextRedisDto {
                Type = ContextType.Chat,
                DbId = entry.Id,
                Command = entry.Command,
                ChatId = entry.ChatId,
                Mode = entry.Mode ?? string.Empty,
                Data = TryDeserializeData(entry.DataJson)
            };
        }

        return new ContextRedisDto {
            Type = ContextType.Chat,
            Command = command,
            ChatId = chatId
        };
    }

    //public async Task SavePrivateContextAsync(PrivateContext ctx)
    //{
    //    if (!ctx.IsDirty) return;
    //    var dto = ctx.Store.ExportDto();
    //    if (dto is null) return;
    //    await SaveSessionStoreAsync(dto).ConfigureAwait(false);
    //    ctx.Store.MarkClean();
    //}

    //public async Task SaveGroupContextAsync(GroupContext ctx)
    //{
    //    var tasks = new List<Task>(2);
    //    if (ctx.IsUserDirty)
    //    {
    //        var dto = ctx.UserStore.ExportDto();
    //        if (dto is not null) tasks.Add(SaveSessionStoreAsync(dto).ContinueWith(_ => ctx.UserStore.MarkClean()));
    //    }
    //    if (ctx.IsChatDirty)
    //    {
    //        var dto = ctx.ChatStore.ExportDto();
    //        if (dto is not null) tasks.Add(SaveChatStoreAsync(dto).ContinueWith(_ => ctx.ChatStore.MarkClean()));
    //    }
    //    if (tasks.Count > 0) await Task.WhenAll(tasks).ConfigureAwait(false);
    //}

    private async Task SaveSessionStoreAsync(ContextRedisDto dto)
    {
        using var scope = _scopeFactory.CreateScope();
        var services = scope.ServiceProvider;
        var userCtxRepo = services.GetRequiredService<IUserContextRepository>();
        var redis = services.GetRequiredService<IContextRedisRepository>();

        var entry = new UserContextEntry {
            Id = dto.DbId,
            UserId = dto.UserId,
            ChatId = dto.ChatId,
            Mode = string.IsNullOrEmpty(dto.Mode) ? null : dto.Mode,
            DataJson = JsonSerializer.Serialize(dto.Data)
        };
        await userCtxRepo.UpsertAsync(entry).ConfigureAwait(false);
        dto.DbId = entry.Id;

        var chatType = (ChatType)dto.ChatType;
        var ok = await redis.SetSessionContextAsync(dto.UserId, chatType, dto.ChatId, dto).ConfigureAwait(false);
        if (!ok) _logger.LogWarning("[Context] Redis 写回 session_context 失败 u={U} t={T} c={C}", dto.UserId, chatType, dto.ChatId);
    }

    private async Task SaveChatStoreAsync(ContextRedisDto dto)
    {
        using var scope = _scopeFactory.CreateScope();
        var services = scope.ServiceProvider;
        var chatCtxRepo = services.GetRequiredService<IChatContextRepository>();
        var redis = services.GetRequiredService<IContextRedisRepository>();

        var entry = new ChatContextEntry {
            Id = dto.DbId,
            Command = dto.Command,
            ChatId = dto.ChatId,
            Mode = string.IsNullOrEmpty(dto.Mode) ? null : dto.Mode,
            DataJson = JsonSerializer.Serialize(dto.Data)
        };
        await chatCtxRepo.UpsertAsync(entry).ConfigureAwait(false);
        dto.DbId = entry.Id;

        var ok = await redis.SetChatContextByCommandAsync(dto.Command, dto.ChatId, dto).ConfigureAwait(false);
        if (!ok) _logger.LogWarning("[Context] Redis 写回 chat_context 失败 cmd={Cmd} c={C}", dto.Command, dto.ChatId);
    }

    #region spec 4.3 三级键空间 API

    /// <summary>
    /// 获取或创建用户级上下文（user:ctx:{userId}）
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <returns>用户级上下文</returns>
    public async Task<UserContext> GetOrCreateUserContextAsync(int userId)
    {
        using var scope = _scopeFactory.CreateScope();
        var redis = scope.ServiceProvider.GetRequiredService<IContextRedisRepository>();

        var dto = await redis.GetUserContextAsync(userId).ConfigureAwait(false);
        return dto is not null ? UserContext.FromRedisDto(dto) : new UserContext { UserId = userId };
    }

    /// <summary>
    /// 获取或创建群聊级上下文（chat:ctx:{chatType}:{chatId}）
    /// </summary>
    /// <param name="chatType">Telegram ChatType</param>
    /// <param name="chatId">Telegram Chat ID</param>
    /// <returns>群聊级上下文</returns>
    public async Task<ChatContext> GetOrCreateChatContextAsync(ChatType chatType, long chatId)
    {
        using var scope = _scopeFactory.CreateScope();
        var redis = scope.ServiceProvider.GetRequiredService<IContextRedisRepository>();

        var dto = await redis.GetChatContextAsync(chatType, chatId).ConfigureAwait(false);
        return dto is not null ? ChatContext.FromRedisDto(dto) : new ChatContext { ChatType = chatType, ChatId = chatId };
    }

    /// <summary>
    /// 获取或创建用户会话级上下文（session:ctx:{userId}:{chatType}:{chatId}，Redis 未命中时回源 DB）
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="chatType">Telegram ChatType</param>
    /// <param name="chatId">Telegram Chat ID</param>
    /// <returns>用户会话级上下文</returns>
    public async Task<SessionContext> GetOrCreateSessionContextAsync(int userId, ChatType chatType, long chatId)
    {
        var dto = await LoadSessionDtoAsync(userId, chatType, chatId).ConfigureAwait(false);
        return SessionContext.FromRedisDto(dto);
    }

    /// <summary>
    /// 写回用户级上下文（Redis，带 TTL）
    /// </summary>
    /// <param name="ctx">用户级上下文</param>
    /// <returns>写回完成的任务</returns>
    public async Task UpdateUserContextAsync(UserContext ctx)
    {
        using var scope = _scopeFactory.CreateScope();
        var redis = scope.ServiceProvider.GetRequiredService<IContextRedisRepository>();

        var ok = await redis.SetUserContextAsync(ctx.UserId, ctx.ToRedisDto()).ConfigureAwait(false);
        if (!ok) _logger.LogWarning("[Context] Redis 写回 user_context 失败 u={U}", ctx.UserId);
    }

    /// <summary>
    /// 写回群聊级上下文（Redis，带 TTL）
    /// </summary>
    /// <param name="ctx">群聊级上下文</param>
    /// <returns>写回完成的任务</returns>
    public async Task UpdateChatContextAsync(ChatContext ctx)
    {
        using var scope = _scopeFactory.CreateScope();
        var redis = scope.ServiceProvider.GetRequiredService<IContextRedisRepository>();

        var ok = await redis.SetChatContextAsync(ctx.ChatType, ctx.ChatId, ctx.ToRedisDto()).ConfigureAwait(false);
        if (!ok) _logger.LogWarning("[Context] Redis 写回 chat_context 失败 t={T} c={C}", ctx.ChatType, ctx.ChatId);
    }

    /// <summary>
    /// 写回用户会话级上下文（Redis + DB）
    /// </summary>
    /// <param name="ctx">用户会话级上下文</param>
    /// <returns>写回完成的任务</returns>
    public async Task UpdateSessionContextAsync(SessionContext ctx)
    {
        var dto = ctx.ToRedisDto();
        await SaveSessionStoreAsync(dto).ConfigureAwait(false);
    }

    /// <summary>
    /// 清除用户会话级上下文（Redis 键删除；DB 记录由下次写入覆盖）
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="chatType">Telegram ChatType</param>
    /// <param name="chatId">Telegram Chat ID</param>
    /// <returns>清除完成的任务</returns>
    public async Task ClearSessionContextAsync(int userId, ChatType chatType, long chatId)
    {
        using var scope = _scopeFactory.CreateScope();
        var redis = scope.ServiceProvider.GetRequiredService<IContextRedisRepository>();

        await redis.DeleteSessionContextAsync(userId, chatType, chatId).ConfigureAwait(false);
    }

    #endregion

    #region 投稿 Context（PostContext 载荷）

    /// <inheritdoc />
    public async Task<PostContext> GetOrCreatePostContext(int userId, ChatType chatType, long chatId)
    {
        var session = await GetOrCreateSessionContextAsync(userId, chatType, chatId).ConfigureAwait(false);
        if (session.Post is not null)
        {
            return session.Post;
        }

        // 回源 post:draft 独立缓存载体
        using var scope = _scopeFactory.CreateScope();
        var draftRepo = scope.ServiceProvider.GetRequiredService<IPostDraftCacheRepository>();
        var draft = await draftRepo.Get(CacheKeys.PostDraftKey(userId, (int)chatType, chatId)).ConfigureAwait(false);
        if (draft is not null)
        {
            return new PostContext {
                UserId = draft.UserId,
                ChatType = draft.ChatType,
                ChatId = draft.ChatId,
                State = Enum.TryParse<PostState>(draft.State, out var s) ? s : PostState.Idle,
                Text = draft.Text,
                MediaList = draft.MediaList
                    .Select(m => new PostMediaItem { FileId = m.FileId, MediaType = m.MediaType, Caption = m.Caption })
                    .ToList(),
                ChannelId = draft.ChannelId,
                StartedAt = draft.CreatedAt,
                UpdatedAt = draft.UpdatedAt,
            };
        }

        return new PostContext { UserId = userId, ChatType = (int)chatType, ChatId = chatId, State = PostState.Idle };
    }

    /// <inheritdoc />
    public async Task UpdatePostContext(PostContext post)
    {
        post.UpdatedAt = DateTime.UtcNow;

        // 1) 同步 SessionContext.Post
        var session = await GetOrCreateSessionContextAsync(post.UserId, (ChatType)post.ChatType, post.ChatId).ConfigureAwait(false);
        session.Post = post;
        await UpdateSessionContextAsync(session).ConfigureAwait(false);

        // 2) 写独立 post:draft 缓存载体（TTL 30 分钟）
        using var scope = _scopeFactory.CreateScope();
        var draftRepo = scope.ServiceProvider.GetRequiredService<IPostDraftCacheRepository>();
        var draft = new PostDraftCache {
            SessionKey = ContextKeys.SessionContextKey(post.UserId, (ChatType)post.ChatType, post.ChatId),
            UserId = post.UserId,
            ChatType = post.ChatType,
            ChatId = post.ChatId,
            Text = post.Text,
            MediaList = post.MediaList
                .Select(m => new PostMediaCacheItem { FileId = m.FileId, MediaType = m.MediaType, Caption = m.Caption })
                .ToList(),
            State = post.State.ToString(),
            ChannelId = post.ChannelId,
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            CreatedAt = post.StartedAt,
            UpdatedAt = post.UpdatedAt,
        };
        await draftRepo.Set(CacheKeys.PostDraftKey(post.UserId, post.ChatType, post.ChatId), draft).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task ClearPostContext(int userId, ChatType chatType, long chatId)
    {
        var session = await GetOrCreateSessionContextAsync(userId, chatType, chatId).ConfigureAwait(false);
        if (session.Post is not null)
        {
            session.Post = null;
            await UpdateSessionContextAsync(session).ConfigureAwait(false);
        }

        using var scope = _scopeFactory.CreateScope();
        var draftRepo = scope.ServiceProvider.GetRequiredService<IPostDraftCacheRepository>();
        await draftRepo.Delete(CacheKeys.PostDraftKey(userId, (int)chatType, chatId)).ConfigureAwait(false);
    }

    #endregion

    #region 命令 Context（命令多步参数收集）

    /// <inheritdoc />
    public async Task BeginCommand(int userId, ChatType chatType, long chatId, string command, IReadOnlyList<CommandParamSpec> paramSpecs, TimeSpan? timeout = null)
    {
        var chatTypeInt = (int)chatType;
        var key = CacheKeys.CommandWaitKey(userId, chatTypeInt, chatId);
        var waitTtl = timeout ?? ICommandWaitCacheRepository.DefaultExpiry;
        var expireAt = DateTime.UtcNow.Add(waitTtl);
        var now = DateTime.UtcNow;

        PendingCommandContext? pending = null;
        if (paramSpecs.Count > 0)
        {
            var names = paramSpecs.Select(p => p.Name).ToList();
            pending = new PendingCommandContext {
                Command = command,
                UserId = userId,
                ChatType = chatTypeInt,
                ChatId = chatId,
                WaitingParamIndex = 0,
                WaitingParamName = names[0],
                TotalParamCount = names.Count,
                ParamNames = names,
                CollectedParams = [],
                ExpireAt = expireAt,
                UpdatedAt = now,
            };

            using var scope = _scopeFactory.CreateScope();
            var waitRepo = scope.ServiceProvider.GetRequiredService<ICommandWaitCacheRepository>();
            var waitCache = new CommandWaitCache {
                CommandKey = key,
                Command = command,
                UserId = userId,
                ChatType = chatTypeInt,
                ChatId = chatId,
                WaitingParamIndex = 0,
                WaitingParamName = names[0],
                TotalParamCount = names.Count,
                ParamNamesJson = JsonSerializer.Serialize(names),
                CollectedParamsJson = JsonSerializer.Serialize(new Dictionary<string, string>()),
                ExpireAt = expireAt,
                CreatedAt = now,
                UpdatedAt = now,
            };
            await waitRepo.Set(key, waitCache, waitTtl).ConfigureAwait(false);
        }

        // 同步 SessionContext.PendingCommand（命令 Context 载荷）
        var session = await GetOrCreateSessionContextAsync(userId, chatType, chatId).ConfigureAwait(false);
        session.PendingCommand = pending;
        await UpdateSessionContextAsync(session).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<PendingCommandContext?> GetPendingCommand(int userId, ChatType chatType, long chatId)
    {
        var key = CacheKeys.CommandWaitKey(userId, (int)chatType, chatId);

        using var scope = _scopeFactory.CreateScope();
        var waitRepo = scope.ServiceProvider.GetRequiredService<ICommandWaitCacheRepository>();
        var wait = await waitRepo.Get(key).ConfigureAwait(false);
        if (wait is null)
        {
            // Redis 键已不存在（过期/未启动），清理 SessionContext 快照
            await ClearPendingSnapshot(userId, chatType, chatId).ConfigureAwait(false);
            return null;
        }

        if (wait.ExpireAt <= DateTime.UtcNow)
        {
            await waitRepo.Delete(key).ConfigureAwait(false);
            await ClearPendingSnapshot(userId, chatType, chatId).ConfigureAwait(false);
            return null;
        }

        return ToPendingContext(wait);
    }

    /// <inheritdoc />
    public async Task<CommandCollectResult> CollectNextParam(int userId, ChatType chatType, long chatId, string value)
    {
        var key = CacheKeys.CommandWaitKey(userId, (int)chatType, chatId);

        using var scope = _scopeFactory.CreateScope();
        var waitRepo = scope.ServiceProvider.GetRequiredService<ICommandWaitCacheRepository>();
        var wait = await waitRepo.Get(key).ConfigureAwait(false);
        if (wait is null)
        {
            await ClearPendingSnapshot(userId, chatType, chatId).ConfigureAwait(false);
            return CommandCollectResult.NotFound;
        }

        if (wait.ExpireAt <= DateTime.UtcNow)
        {
            await waitRepo.Delete(key).ConfigureAwait(false);
            await ClearPendingSnapshot(userId, chatType, chatId).ConfigureAwait(false);
            return CommandCollectResult.Expired;
        }

        var collected = TryDeserializeCollectedParams(wait.CollectedParamsJson);
        collected[wait.WaitingParamName] = value;

        var nextIndex = wait.WaitingParamIndex + 1;
        if (nextIndex >= wait.TotalParamCount)
        {
            // 参数收齐：清理等待态，返回 Completed（调用方执行命令）
            await waitRepo.Delete(key).ConfigureAwait(false);
            await ClearPendingSnapshot(userId, chatType, chatId).ConfigureAwait(false);
            return CommandCollectResult.Completed;
        }

        var names = TryDeserializeParamNames(wait.ParamNamesJson);
        var updated = wait with {
            WaitingParamIndex = nextIndex,
            WaitingParamName = nextIndex < names.Count ? names[nextIndex] : string.Empty,
            CollectedParamsJson = JsonSerializer.Serialize(collected),
            UpdatedAt = DateTime.UtcNow,
        };
        await waitRepo.Set(key, updated).ConfigureAwait(false);

        // 同步 SessionContext.PendingCommand 快照
        var session = await GetOrCreateSessionContextAsync(userId, chatType, chatId).ConfigureAwait(false);
        session.PendingCommand = ToPendingContext(updated);
        await UpdateSessionContextAsync(session).ConfigureAwait(false);

        return CommandCollectResult.Collected;
    }

    /// <inheritdoc />
    public async Task CancelCommand(int userId, ChatType chatType, long chatId)
    {
        using var scope = _scopeFactory.CreateScope();
        var waitRepo = scope.ServiceProvider.GetRequiredService<ICommandWaitCacheRepository>();
        await waitRepo.Delete(CacheKeys.CommandWaitKey(userId, (int)chatType, chatId)).ConfigureAwait(false);

        await ClearPendingSnapshot(userId, chatType, chatId).ConfigureAwait(false);
    }

    /// <summary>清理 SessionContext.PendingCommand 快照</summary>
    private async Task ClearPendingSnapshot(int userId, ChatType chatType, long chatId)
    {
        var session = await GetOrCreateSessionContextAsync(userId, chatType, chatId).ConfigureAwait(false);
        if (session.PendingCommand is not null)
        {
            session.PendingCommand = null;
            await UpdateSessionContextAsync(session).ConfigureAwait(false);
        }
    }

    /// <summary>CommandWaitCache → PendingCommandContext</summary>
    private static PendingCommandContext ToPendingContext(CommandWaitCache wait)
    {
        return new PendingCommandContext {
            Command = wait.Command,
            UserId = wait.UserId,
            ChatType = wait.ChatType,
            ChatId = wait.ChatId,
            WaitingParamIndex = wait.WaitingParamIndex,
            WaitingParamName = wait.WaitingParamName,
            TotalParamCount = wait.TotalParamCount,
            ParamNames = TryDeserializeParamNames(wait.ParamNamesJson),
            CollectedParams = TryDeserializeCollectedParams(wait.CollectedParamsJson),
            ExpireAt = wait.ExpireAt,
            UpdatedAt = wait.UpdatedAt,
        };
    }

    private static Dictionary<string, string> TryDeserializeCollectedParams(string json)
    {
        try { return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? []; }
        catch { return []; }
    }

    private static List<string> TryDeserializeParamNames(string json)
    {
        try { return JsonSerializer.Deserialize<List<string>>(json) ?? []; }
        catch { return []; }
    }

    #endregion

    private static Dictionary<string, string> TryDeserializeData(string json)
    {
        try { return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? []; }
        catch { return []; }
    }
}
