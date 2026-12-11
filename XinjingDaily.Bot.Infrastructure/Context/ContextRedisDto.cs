namespace XinjingDaily.Bot.Infrastructure.Context;

/// <summary>
/// Context 序列化到 Redis 的 DTO 载体（JSON 序列化）
/// 兼容 User/Chat/Session 三级上下文，通过 <see cref="Type"/> 区分
/// </summary>
public sealed class ContextRedisDto
{
    /// <summary>数据类型（User/Chat/Session）</summary>
    public ContextType Type { get; set; }

    /// <summary>DB 主键（UserContextEntry / ChatContextEntry.Id，0 表示未落库）</summary>
    public int DbId { get; set; }

    /// <summary>UserInfo 主键</summary>
    public int UserId { get; set; }

    /// <summary>Telegram ChatType 数值</summary>
    public int ChatType { get; set; }

    /// <summary>Telegram Chat ID</summary>
    public long ChatId { get; set; }

    /// <summary>命令名（命令级群上下文 / chat_context 表用）</summary>
    public string Command { get; set; } = string.Empty;

    /// <summary>当前会话 Mode</summary>
    public string Mode { get; set; } = string.Empty;

    /// <summary>SessionContext 投稿状态机状态</summary>
    public string SessionState { get; set; } = string.Empty;

    /// <summary>SessionContext 草稿 JSON</summary>
    public string DraftJson { get; set; } = string.Empty;

    /// <summary>SessionContext 素材列表 JSON</summary>
    public string MediaJson { get; set; } = string.Empty;

    /// <summary>SessionContext 投稿 Context 载荷 JSON（PostContext，spec 6.2）</summary>
    public string PostJson { get; set; } = string.Empty;

    /// <summary>SessionContext 命令 Context 载荷 JSON（PendingCommandContext，多步参数收集）</summary>
    public string CommandJson { get; set; } = string.Empty;

    /// <summary>KV 数据</summary>
    public Dictionary<string, string> Data { get; set; } = [];
}
