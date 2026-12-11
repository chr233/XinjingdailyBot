using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;

namespace XinjingDaily.Bot.Entry.Entries.Posts;

/// <summary>
/// 反馈设置表（评审反馈权重）
/// </summary>
[SugarTable("feedback_settings", TableDescription = "反馈设置")]
[SugarIndex("i_feedback_settings_bot", nameof(BotId), OrderByType.Asc, true)]
public sealed record FeedbackSetting : ICreateAt, IModifyAt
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
    /// 触发反馈所需反应数
    /// </summary>
    public int ReactionLimit { get; set; } = 10;

    /// <summary>
    /// 反馈权重表(reaction -> score)
    /// </summary>
    [SugarColumn(IsJson = true)]
    public Dictionary<string, int> ScoreWeights { get; set; } = [];

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    /// <inheritdoc cref="IModifyAt"/>
    public DateTime ModifyAt { get; set; } = DateTime.MinValue;
}
