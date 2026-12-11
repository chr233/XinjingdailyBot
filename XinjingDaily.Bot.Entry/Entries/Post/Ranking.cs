using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;

namespace XinjingDaily.Bot.Entry.Entries.Posts;

/// <summary>
/// 排行榜条目（存于 rankings.snapshot_json）
/// </summary>
public sealed record RankingItem
{
    /// <summary>
    /// 投稿主键
    /// </summary>
    public int PostId { get; set; }

    /// <summary>
    /// 标题
    /// </summary>
    public string Title { get; set; } = "";

    /// <summary>
    /// 得分
    /// </summary>
    public long Score { get; set; }

    /// <summary>
    /// 名次
    /// </summary>
    public int Rank { get; set; }
}

/// <summary>
/// 排行榜表
/// </summary>
[SugarTable("rankings", TableDescription = "排行榜表")]
[SugarIndex("i_rankings_bot_type", nameof(BotId), OrderByType.Asc, nameof(RankingType), OrderByType.Asc)]
public sealed record Ranking : ICreateAt, IModifyAt
{
    /// <summary>
    /// 排行榜主键
    /// </summary>
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
    public int RankingId { get; set; }

    /// <summary>
    /// Bot 实例 ID
    /// </summary>
    public int BotId { get; set; } = 1;

    /// <summary>
    /// 排行榜类型
    /// </summary>
    public int RankingType { get; set; }

    /// <summary>
    /// 排行榜标题
    /// </summary>
    [SugarColumn(Length = 128)]
    public string Title { get; set; } = "";

    /// <summary>
    /// 统计周期开始
    /// </summary>
    public DateTime PeriodStart { get; set; }

    /// <summary>
    /// 统计周期结束
    /// </summary>
    public DateTime PeriodEnd { get; set; }

    /// <summary>
    /// TopN 快照
    /// </summary>
    [SugarColumn(ColumnName = "snapshot_json", IsJson = true)]
    public List<RankingItem> SnapshotJson { get; set; } = [];

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    /// <inheritdoc cref="IModifyAt"/>
    public DateTime ModifyAt { get; set; } = DateTime.MinValue;
}
