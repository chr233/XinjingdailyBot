using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;

namespace XinjingDaily.Bot.Entry.Entries.Posts;

/// <summary>
/// 审核记录表
/// </summary>
[SugarTable("review_logs", TableDescription = "审核记录")]
[SugarIndex("i_review_logs_post", nameof(PostId), OrderByType.Asc, nameof(CreateAt), OrderByType.Desc)]
public sealed record ReviewLog : ICreateAt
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
    /// 投稿主键
    /// </summary>
    public int PostId { get; set; }

    /// <summary>
    /// 审核人用户 ID
    /// </summary>
    public long ReviewerUId { get; set; } = -1;

    /// <summary>
    /// 审核动作 (0 未知, 1 通过, 2 拒绝)
    /// </summary>
    public int Action { get; set; }

    /// <summary>
    /// 审核原因
    /// </summary>
    [SugarColumn(IsNullable = true, Length = 500)]
    public string? Reason { get; set; }

    /// <summary>
    /// 关联频道 ID 列表
    /// </summary>
    [SugarColumn(IsJson = true)]
    public List<long> ChannelIds { get; set; } = [];

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
}
