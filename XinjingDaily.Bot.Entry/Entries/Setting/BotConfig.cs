using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;

namespace XinjingDaily.Bot.Entry.Entries.Settings;

/// <summary>
/// Bot 实例配置表（多 Bot 隔离运行）
/// </summary>
[SugarTable("bot_config", TableDescription = "Bot 实例配置")]
[SugarIndex("i_bot_config_bot", nameof(BotId), OrderByType.Asc, true)]
public sealed record BotConfig : ICreateAt, IModifyAt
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
    /// Bot 名称
    /// </summary>
    [SugarColumn(Length = 128)]
    public string Name { get; set; } = "";

    /// <summary>
    /// Bot Token
    /// </summary>
    [SugarColumn(Length = 255)]
    public string Token { get; set; } = "";

    /// <summary>
    /// 经验系数
    /// </summary>
    public double ExpRate { get; set; } = 1.0;

    /// <summary>
    /// 积分系数
    /// </summary>
    public double PointsRate { get; set; } = 1.0;

    /// <summary>
    /// 每日投稿上限
    /// </summary>
    public int DailyPostLimit { get; set; } = 5;

    /// <summary>
    /// 审核模式 (0 人工, 1 自动)
    /// </summary>
    public int ReviewMode { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    /// <inheritdoc cref="IModifyAt"/>
    public DateTime ModifyAt { get; set; } = DateTime.MinValue;
}
