namespace XinjingDaily.Bot.Infrastructure.Context;

/// <summary>
/// 投稿状态机状态（PostContext 承载，spec 6.2 渐进式状态机）
/// </summary>
public enum PostState
{
    /// <summary>空闲</summary>
    Idle = 0,

    /// <summary>收集内容中（/post 启动）</summary>
    Collecting = 1,

    /// <summary>已满 9 条媒体 / 手动截止，待提交</summary>
    Complete = 2,

    /// <summary>已取消（/cancel 或超时）</summary>
    Canceled = 3,

    /// <summary>已提交（进入审核链路）</summary>
    Submitted = 4,
}

/// <summary>
/// 投稿 Context 载荷（挂 SessionContext 键空间，spec 6.2 草稿模型）
/// 区分于命令 Context：仅承载投稿流程状态机（草稿/素材列表/当前阶段/频道选择）
/// </summary>
public sealed class PostContext
{
    /// <summary>UserInfo 主键</summary>
    public int UserId { get; set; }

    /// <summary>Telegram ChatType 数值</summary>
    public int ChatType { get; set; }

    /// <summary>Telegram Chat ID</summary>
    public long ChatId { get; set; }

    /// <summary>投稿状态机状态</summary>
    public PostState State { get; set; } = PostState.Idle;

    /// <summary>文本内容（TextBuilder 累积结果，换行分隔拼接）</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>素材列表（媒体最多 9 条，MediaGroup 一组按一合并计数）</summary>
    public List<PostMediaItem> MediaList { get; set; } = [];

    /// <summary>目标频道 ID（/post #频道名 或 /channel 切换后落位）</summary>
    public long? ChannelId { get; set; }

    /// <summary>启动时间（UTC）</summary>
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;

    /// <summary>更新时间（UTC）</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// 投稿素材项（spec 6.2 Draft.MediaList 元素）
/// </summary>
public sealed record PostMediaItem
{
    /// <summary>Telegram 文件标识</summary>
    public string FileId { get; init; } = string.Empty;

    /// <summary>媒体类型：Photo / Video / Document / Animation / Audio</summary>
    public string MediaType { get; init; } = string.Empty;

    /// <summary>可选说明文字</summary>
    public string? Caption { get; init; }
}
