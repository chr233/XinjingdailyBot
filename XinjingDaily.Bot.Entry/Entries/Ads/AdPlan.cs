using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;

namespace XinjingDaily.Bot.Entry.Entries.Ads;

/// <summary>
/// 广告计划表（由 advertise 演进）
/// </summary>
[SugarTable("ad_plans", TableDescription = "广告计划")]
[SugarIndex("i_ad_plans_bot", nameof(BotId), OrderByType.Asc)]
public sealed record AdPlan : ICreateAt, IModifyAt
{
    /// <summary>
    /// 主键
    /// </summary>
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
    public int Id { get; set; }

    /// <summary>
    /// Bot 实例 ID
    /// </summary>
    public int BotId { get; set; } = 1;

    /// <summary>
    /// 计划名称
    /// </summary>
    [SugarColumn(Length = 128)]
    public string Name { get; set; } = "";

    /// <summary>
    /// 关联投稿 ID
    /// </summary>
    public int PostId { get; set; }

    /// <summary>
    /// 是否自动置顶消息
    /// </summary>
    public bool IsPinTop { get; set; }

    /// <summary>
    /// 是否自动置底消息
    /// </summary>
    public bool IsPinBottom { get; set; }

    /// <summary>
    /// 展示权重
    /// </summary>
    public int Weight { get; set; }

    /// <summary>
    /// 是否自动删除
    /// </summary>
    public bool AutoDelete { get; set; }

    /// <summary>
    /// 外部链接1
    /// </summary>
    [SugarColumn(IsNullable = true, Length = 1000)]
    public string? Link1 { get; set; }
    /// <summary>
    /// 外部链接2
    /// </summary>
    [SugarColumn(IsNullable = true, Length = 1000)]
    public string? Link2 { get; set; }
    /// <summary>
    /// 外部链接3
    /// </summary>
    [SugarColumn(IsNullable = true, Length = 1000)]
    public string? Link3 { get; set; }
    /// <summary>
    /// 外部链接4
    /// </summary>
    [SugarColumn(IsNullable = true, Length = 1000)]
    public string? Link4 { get; set; }
    /// <summary>
    /// 外部链接5
    /// </summary>
    [SugarColumn(IsNullable = true, Length = 1000)]
    public string? Link5 { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 上次发布时间
    /// </summary>
    public DateTime LastPostAt { get; set; } = DateTime.MinValue;

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    /// <inheritdoc cref="IModifyAt"/>
    public DateTime ModifyAt { get; set; } = DateTime.MinValue;
}
