namespace XinjingDaily.Bot.Infrastructure.Caching.Redis;

/// <summary>
/// 命令参数等待缓存（命令多步参数收集的 Redis 载体）
/// Redis Key：cmd:wait:{userId}:{chatType}:{chatId}，默认 TTL 5 分钟
/// 场景：/ban 先发送，缺少目标用户参数时进入等待态；下一条消息自动路由到等待中的命令继续收集参数
/// </summary>
public sealed record CommandWaitCache
{
    /// <summary>命令标识键（cmd:wait:{userId}:{chatType}:{chatId}）</summary>
    public string CommandKey { get; init; } = string.Empty;

    /// <summary>当前等待收集的命令名（如 ban）</summary>
    public string Command { get; init; } = string.Empty;

    /// <summary>UserInfo 主键</summary>
    public int UserId { get; init; }

    /// <summary>Telegram ChatType 数值</summary>
    public int ChatType { get; init; }

    /// <summary>Telegram Chat ID</summary>
    public long ChatId { get; init; }

    /// <summary>下一个待收集参数索引（0-based）</summary>
    public int WaitingParamIndex { get; init; }

    /// <summary>下一个待收集参数名称（如 target）</summary>
    public string WaitingParamName { get; init; } = string.Empty;

    /// <summary>参数总数（命令声明清单长度，用于收齐判定）</summary>
    public int TotalParamCount { get; init; }

    /// <summary>参数名清单 JSON（List&lt;string&gt; 序列化，用于推进 WaitingParamName）</summary>
    public string ParamNamesJson { get; init; } = string.Empty;

    /// <summary>已收集参数 JSON（Dictionary&lt;string,string&gt; 序列化）</summary>
    public string CollectedParamsJson { get; init; } = string.Empty;

    /// <summary>过期时间点（UTC，到达后等待态自动失效）</summary>
    public DateTime ExpireAt { get; init; }

    /// <summary>创建时间（UTC）</summary>
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    /// <summary>更新时间（UTC）</summary>
    public DateTime UpdatedAt { get; init; } = DateTime.UtcNow;
}
