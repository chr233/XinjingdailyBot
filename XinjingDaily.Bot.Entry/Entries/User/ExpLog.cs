using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;

namespace XinjingDaily.Bot.Entry.Entries.Users;

/// <summary>
/// 经验变动流水表
/// </summary>
[SugarTable("exp_logs", TableDescription = "经验变动流水")]
[SugarIndex("i_exp_logs_user", nameof(UserId), OrderByType.Asc, nameof(CreateAt), OrderByType.Desc)]
public sealed record ExpLog : ICreateAt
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
    /// 用户主键
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// 经验变动值
    /// </summary>
    public int ExpChange { get; set; }

    /// <summary>
    /// 变动原因
    /// </summary>
    [SugarColumn(Length = 255)]
    public string Reason { get; set; } = "";

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
}
