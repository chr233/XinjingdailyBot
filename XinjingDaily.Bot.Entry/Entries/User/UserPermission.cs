using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;

namespace XinjingDaily.Bot.Entry.Entries.Users;

/// <summary>
/// 用户权限表（按 Bot 隔离）
/// </summary>
[SugarTable("user_permissions", TableDescription = "用户权限表")]
[SugarIndex("i_user_permissions_user_bot", nameof(UserId), OrderByType.Asc, nameof(BotId), OrderByType.Asc, true)]
public sealed record UserPermission : ICreateAt, IModifyAt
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
    /// 用户主键
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// 权限值
    /// </summary>
    public int Permission { get; set; }

    /// <summary>
    /// 是否授予
    /// </summary>
    public bool IsGranted { get; set; } = true;

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime ExpiredAt { get; set; } = DateTime.MaxValue;

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    /// <inheritdoc cref="IModifyAt"/>
    public DateTime ModifyAt { get; set; } = DateTime.MinValue;
}
