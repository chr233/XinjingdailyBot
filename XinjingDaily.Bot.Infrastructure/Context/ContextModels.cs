using System.Text.Json;

namespace XinjingDaily.Bot.Infrastructure.Context;

/// <summary>
/// 投稿状态机状态（SessionContext 承载）
/// </summary>
public enum SessionState
{
    /// <summary>空闲</summary>
    Idle = 0,

    /// <summary>收集内容中</summary>
    Collecting = 1,

    /// <summary>提交处理中</summary>
    Submitting = 2,

    /// <summary>已完成</summary>
    Complete = 3,

    /// <summary>已取消</summary>
    Canceled = 4,
}

/// <summary>
/// 用户级上下文（跨会话共享，键 user:ctx:{userId}）
/// </summary>
public sealed class UserContext
{
    /// <summary>UserInfo 主键</summary>
    public int UserId { get; set; }

    /// <summary>当前会话 Mode</summary>
    public string Mode { get; set; } = string.Empty;

    /// <summary>KV 数据</summary>
    public Dictionary<string, string> Data { get; set; } = [];

    /// <summary>转 Redis DTO</summary>
    public ContextRedisDto ToRedisDto()
    {
        return new ContextRedisDto {
            Type = ContextType.User,
            UserId = UserId,
            Mode = Mode,
            Data = Data,
        };
    }

    /// <summary>从 Redis DTO 还原</summary>
    public static UserContext FromRedisDto(ContextRedisDto dto)
    {
        return new UserContext {
            UserId = dto.UserId,
            Mode = dto.Mode,
            Data = dto.Data,
        };
    }
}

/// <summary>
/// 群聊级上下文（群维度共享，键 chat:ctx:{chatType}:{chatId}）
/// </summary>
public sealed class ChatContext
{
    /// <summary>Telegram Chat 类型</summary>
    public Telegram.Bot.Types.Enums.ChatType ChatType { get; set; }

    /// <summary>Telegram Chat ID</summary>
    public long ChatId { get; set; }

    /// <summary>群设置 Mode</summary>
    public string Mode { get; set; } = string.Empty;

    /// <summary>KV 数据</summary>
    public Dictionary<string, string> Data { get; set; } = [];

    /// <summary>转 Redis DTO</summary>
    public ContextRedisDto ToRedisDto()
    {
        return new ContextRedisDto {
            Type = ContextType.Chat,
            ChatType = (int)ChatType,
            ChatId = ChatId,
            Mode = Mode,
            Data = Data,
        };
    }

    /// <summary>从 Redis DTO 还原</summary>
    public static ChatContext FromRedisDto(ContextRedisDto dto)
    {
        return new ChatContext {
            ChatType = (Telegram.Bot.Types.Enums.ChatType)dto.ChatType,
            ChatId = dto.ChatId,
            Mode = dto.Mode,
            Data = dto.Data,
        };
    }
}

/// <summary>
/// 用户会话级上下文（键 session:ctx:{userId}:{chatType}:{chatId}）
/// 承载投稿状态机、草稿、素材列表、多轮对话状态
/// </summary>
public sealed class SessionContext
{
    /// <summary>UserInfo 主键</summary>
    public int UserId { get; set; }

    /// <summary>Telegram Chat 类型（私聊/群聊会话隔离）</summary>
    public Telegram.Bot.Types.Enums.ChatType ChatType { get; set; }

    /// <summary>Telegram Chat ID</summary>
    public long ChatId { get; set; }

    /// <summary>投稿状态机状态</summary>
    public SessionState State { get; set; } = SessionState.Idle;

    /// <summary>草稿 JSON</summary>
    public string DraftJson { get; set; } = string.Empty;

    /// <summary>素材列表</summary>
    public List<string> MediaList { get; set; } = [];

    /// <summary>多轮对话 Mode</summary>
    public string Mode { get; set; } = string.Empty;

    /// <summary>KV 数据</summary>
    public Dictionary<string, string> Data { get; set; } = [];

    /// <summary>投稿 Context 载荷（投稿状态机：草稿/素材列表/当前阶段/频道选择）</summary>
    public PostContext? Post { get; set; }

    /// <summary>命令 Context 载荷（命令多步参数收集：当前命令/已收集参数/等待索引）</summary>
    public PendingCommandContext? PendingCommand { get; set; }

    /// <summary>转 Redis DTO</summary>
    public ContextRedisDto ToRedisDto()
    {
        return new ContextRedisDto {
            Type = ContextType.Session,
            UserId = UserId,
            ChatType = (int)ChatType,
            ChatId = ChatId,
            SessionState = State.ToString(),
            DraftJson = DraftJson,
            MediaJson = MediaList.Count > 0 ? JsonSerializer.Serialize(MediaList) : string.Empty,
            PostJson = Post is null ? string.Empty : JsonSerializer.Serialize(Post),
            CommandJson = PendingCommand is null ? string.Empty : JsonSerializer.Serialize(PendingCommand),
            Mode = Mode,
            Data = Data,
        };
    }

    /// <summary>从 Redis DTO 还原</summary>
    public static SessionContext FromRedisDto(ContextRedisDto dto)
    {
        var mediaList = new List<string>();
        if (!string.IsNullOrEmpty(dto.MediaJson))
        {
            try { mediaList = JsonSerializer.Deserialize<List<string>>(dto.MediaJson) ?? []; }
            catch (JsonException) { mediaList = []; }
        }

        var state = SessionState.Idle;
        if (Enum.TryParse<SessionState>(dto.SessionState, out var parsed))
        {
            state = parsed;
        }

        var post = TryDeserializePost(dto);
        var pending = TryDeserializePendingCommand(dto);

        return new SessionContext {
            UserId = dto.UserId,
            ChatType = (Telegram.Bot.Types.Enums.ChatType)dto.ChatType,
            ChatId = dto.ChatId,
            State = state,
            DraftJson = dto.DraftJson,
            MediaList = mediaList,
            Mode = dto.Mode,
            Data = dto.Data,
            Post = post,
            PendingCommand = pending,
        };
    }

    /// <summary>
    /// 还原投稿 Context：优先读取 PostJson；为空时从旧 DraftJson/MediaList 字段迁移（兼容既有数据）
    /// </summary>
    private static PostContext? TryDeserializePost(ContextRedisDto dto)
    {
        if (!string.IsNullOrEmpty(dto.PostJson))
        {
            try { return JsonSerializer.Deserialize<PostContext>(dto.PostJson); }
            catch (JsonException) { return null; }
        }

        // 旧数据迁移：DraftJson/MediaList 有值则构建 PostContext
        if (string.IsNullOrEmpty(dto.DraftJson) && string.IsNullOrEmpty(dto.MediaJson))
        {
            return null;
        }

        var mediaItems = new List<PostMediaItem>();
        try
        {
            var legacy = JsonSerializer.Deserialize<List<string>>(dto.MediaJson);
            if (legacy is not null)
            {
                foreach (var fileId in legacy)
                {
                    if (!string.IsNullOrEmpty(fileId))
                    {
                        mediaItems.Add(new PostMediaItem { FileId = fileId, MediaType = "Unknown" });
                    }
                }
            }
        }
        catch (JsonException) { }

        return new PostContext {
            UserId = dto.UserId,
            ChatType = dto.ChatType,
            ChatId = dto.ChatId,
            State = PostState.Collecting,
            Text = dto.DraftJson,
            MediaList = mediaItems,
            StartedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
    }

    /// <summary>还原命令 Context（PendingCommandJson）</summary>
    private static PendingCommandContext? TryDeserializePendingCommand(ContextRedisDto dto)
    {
        if (string.IsNullOrEmpty(dto.CommandJson))
        {
            return null;
        }

        try { return JsonSerializer.Deserialize<PendingCommandContext>(dto.CommandJson); }
        catch (JsonException) { return null; }
    }
}
