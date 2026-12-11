using SqlSugar;
using XinjingDaily.Bot.Entry.Columns;
using XinjingDaily.Bot.Infrastructure.Enums;

namespace XinjingDaily.Bot.Entry.Entries.Bot;

[SugarTable("bot_info", TableDescription = "机器人信息")]
public sealed record BotInfo : ICreateAt, IModifyAt
{
    [SugarColumn(IsPrimaryKey = true)]
    public string Id { get; set; } = "";

    public long UserId { get; set; }

    public string? UserName { get; set; }

    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    public EBotStatus Status { get; set; }

    /// <inheritdoc cref="ICreateAt"/>
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    /// <inheritdoc cref="IModifyAt"/>
    public DateTime ModifyAt { get; set; } = DateTime.MinValue;
}
