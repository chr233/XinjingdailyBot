using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;

namespace XinjingDaily.Bot.Entry.Entries.Channel;

/// <summary>
/// 频道表（按 Bot 隔离的发布/转发频道）
/// </summary>
[SugarTable("channels", TableDescription = "频道表")]
[SugarIndex("i_channels_bot_channel", nameof(BotId), OrderByType.Asc, nameof(ChannelId), OrderByType.Asc, true)]
public sealed record Channel : ICreateAt, IModifyAt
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
    /// Telegram 频道 ID
    /// </summary>
    public long ChannelId { get; set; }

    /// <summary>
    /// 频道名称
    /// </summary>
    [SugarColumn(Length = 128)]
    public string Name { get; set; } = "";

    /// <summary>
    /// 频道标题
    /// </summary>
    [SugarColumn(IsNullable = true, Length = 255)]
    public string? Title { get; set; }

    /// <summary>
    /// 频道描述
    /// </summary>
    [SugarColumn(IsNullable = true, Length = 500)]
    public string? Description { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    /// <inheritdoc cref="IModifyAt"/>
    public DateTime ModifyAt { get; set; } = DateTime.MinValue;
}
