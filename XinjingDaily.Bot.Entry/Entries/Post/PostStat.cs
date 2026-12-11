using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;

namespace XinjingDaily.Bot.Entry.Entries.Posts;

/// <summary>
/// 投稿统计表（按频道聚合）
/// </summary>
[SugarTable("post_stats", TableDescription = "投稿统计")]
[SugarIndex("i_post_stats_channel_msg", nameof(ChannelId), OrderByType.Asc, nameof(ChannelMessageId), OrderByType.Asc, true)]
public sealed record PostStat : ICreateAt, IModifyAt
{
    /// <summary>
    /// 主键
    /// </summary>
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; }

    /// <summary>
    /// Bot 实例 ID
    /// </summary>
    public int BotId { get; set; } = 1;

    /// <summary>
    /// 频道主键
    /// </summary>
    public int ChannelId { get; set; }

    /// <summary>
    /// 频道内消息 ID
    /// </summary>
    public long ChannelMessageId { get; set; }

    /// <summary>
    /// 浏览量
    /// </summary>
    public int ViewCount { get; set; }

    /// <summary>
    /// 反应数量
    /// </summary>
    public int ReactionCount { get; set; }

    /// <summary>
    /// 正面反应率
    /// </summary>
    public int PositiveReactionRate { get; set; }

    /// <summary>
    /// 回复数量
    /// </summary>
    public int ReplyCount { get; set; }

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    /// <inheritdoc cref="IModifyAt"/>
    public DateTime ModifyAt { get; set; } = DateTime.MinValue;
}
