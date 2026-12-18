namespace XinjingDaily.Bot.Infrastructure.Caching.Redis;

/// <summary>
/// 投稿草稿媒体项（spec 6.2 Draft.MediaList 元素：FileId + 类型）
/// </summary>
public sealed record PostMediaCacheItem
{
    /// <summary>Telegram 文件标识</summary>
    public string FileId { get; init; } = string.Empty;

    /// <summary>媒体类型：Photo / Video / Document / Animation / Audio</summary>
    public string MediaType { get; init; } = string.Empty;

    /// <summary>可选说明文字</summary>
    public string? Caption { get; init; }
}

/// <summary>
/// 投稿草稿缓存（SessionContext 草稿/素材列表的 Redis 载体，spec 6.2 草稿模型）
/// Redis Key：post:draft:{userId}:{chatType}:{chatId}，默认 TTL 30 分钟
/// </summary>
public sealed record PostDraftCache
{
    /// <summary>SessionContext 键（session:ctx:{userId}:{chatType}:{chatId}）</summary>
    public string SessionKey { get; init; } = string.Empty;

    /// <summary>UserInfo 主键</summary>
    public int UserId { get; init; }

    /// <summary>Telegram ChatType 数值（Private/Group/Supergroup/Channel）</summary>
    public int ChatType { get; init; }

    /// <summary>Telegram Chat ID</summary>
    public long ChatId { get; init; }

    /// <summary>已拼接的文本内容（TextBuilder 累积结果）</summary>
    public string Text { get; init; } = string.Empty;

    /// <summary>素材列表（媒体最多 9 条）</summary>
    public List<PostMediaCacheItem> MediaList { get; init; } = [];

    /// <summary>投稿状态机状态（Idle/Collecting/Complete/Canceled/Submitted）</summary>
    public string State { get; init; } = "Idle";

    /// <summary>目标频道 ID（/post #频道名 或 /channel 切换后落位）</summary>
    public long? ChannelId { get; init; }

    /// <summary>最后更新时间戳（Unix 秒）</summary>
    public long Timestamp { get; init; }

    /// <summary>创建时间（UTC）</summary>
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    /// <summary>更新时间（UTC）</summary>
    public DateTime UpdatedAt { get; init; } = DateTime.UtcNow;
}
