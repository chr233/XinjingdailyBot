using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;

namespace XinjingDaily.Bot.Entry.Entries.Ads;

/// <summary>
/// 广告内容表
/// </summary>
[SugarTable("ad_contents", TableDescription = "广告内容")]
[SugarIndex("i_ad_contents_plan", nameof(AdPlanId), OrderByType.Asc)]
public sealed record AdContent : ICreateAt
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
    /// 广告计划主键
    /// </summary>
    public int AdPlanId { get; set; }

    /// <summary>
    /// 标题
    /// </summary>
    [SugarColumn(Length = 255)]
    public string Title { get; set; } = "";

    /// <summary>
    /// 内容
    /// </summary>
    [SugarColumn(IsNullable = true, Length = 2000)]
    public string? Content { get; set; }

    /// <summary>
    /// 媒体地址
    /// </summary>
    [SugarColumn(IsNullable = true, Length = 1000)]
    public string? MediaUrl { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
}
