using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;

namespace XinjingDaily.Bot.Entry.Entries.Posts;

/// <summary>
/// 投稿频道关联表（多频道发布）
/// </summary>
[SugarTable("post_channels", TableDescription = "投稿频道关联")]
[SugarIndex("i_post_channels_post", nameof(PostId), OrderByType.Asc)]
[SugarIndex("i_post_channels_channel", nameof(ChannelId), OrderByType.Asc)]
public sealed record PostChannel : ICreateAt
{
    /// <summary>
    /// 投稿主键
    /// </summary>
    [SugarColumn(IsPrimaryKey = true)]
    public int PostId { get; set; }

    /// <summary>
    /// 频道主键
    /// </summary>
    [SugarColumn(IsPrimaryKey = true)]
    public int ChannelId { get; set; }

    /// <summary>
    /// 发布到频道的消息 ID
    /// </summary>
    public long ChannelMessageId { get; set; } = -1;

    /// <summary>
    /// 是否主频道
    /// </summary>
    public bool IsPrimary { get; set; }

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
}
