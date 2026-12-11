using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;

namespace XinjingDaily.Bot.Entry.Entries.Users;

/// <summary>
/// 道具表
/// </summary>
[SugarTable("items", TableDescription = "道具表")]
[SugarIndex("i_items_bot", nameof(BotId), OrderByType.Asc)]
public sealed record Item : ICreateAt, IModifyAt
{
    /// <summary>
    /// 道具主键
    /// </summary>
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
    public int ItemId { get; set; }

    /// <summary>
    /// Bot 实例 ID
    /// </summary>
    public int BotId { get; set; } = 1;

    /// <summary>
    /// 道具名称
    /// </summary>
    [SugarColumn(Length = 128)]
    public string Name { get; set; } = "";

    /// <summary>
    /// 道具描述
    /// </summary>
    [SugarColumn(IsNullable = true, Length = 255)]
    public string? Description { get; set; }

    /// <summary>
    /// 道具类型
    /// </summary>
    public int ItemType { get; set; }

    /// <summary>
    /// 售价(积分)
    /// </summary>
    public int Price { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    /// <inheritdoc cref="IModifyAt"/>
    public DateTime ModifyAt { get; set; } = DateTime.MinValue;
}
