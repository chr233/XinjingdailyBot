namespace XinjingDaily.Bot.Infrastructure.Context;

/// <summary>
/// 命令参数清单声明（多步参数收集的静态定义，不参与序列化）
/// 示例：/ban 声明 [("target", "目标用户链接或 ID")]，缺参时进入等待态
/// </summary>
public sealed record CommandParamSpec(string Name, string Hint, bool IsRequired = true);

/// <summary>
/// 命令 Context 载荷（挂 SessionContext 键空间 + 独立 cmd:wait 键）
/// 承载命令多步参数收集状态：当前命令、已收集参数列表、等待的参数索引/名称、超时时间
/// </summary>
public sealed class PendingCommandContext
{
    /// <summary>当前等待收集的命令名（如 ban）</summary>
    public string Command { get; set; } = string.Empty;

    /// <summary>UserInfo 主键</summary>
    public int UserId { get; set; }

    /// <summary>Telegram ChatType 数值</summary>
    public int ChatType { get; set; }

    /// <summary>Telegram Chat ID</summary>
    public long ChatId { get; set; }

    /// <summary>下一个待收集参数索引（0-based）</summary>
    public int WaitingParamIndex { get; set; }

    /// <summary>下一个待收集参数名称（如 target）</summary>
    public string WaitingParamName { get; set; } = string.Empty;

    /// <summary>参数总数（命令声明清单长度，用于收齐判定）</summary>
    public int TotalParamCount { get; set; }

    /// <summary>参数名清单（用于推进 WaitingParamName）</summary>
    public List<string> ParamNames { get; set; } = [];

    /// <summary>已收集参数（参数名 → 值）</summary>
    public Dictionary<string, string> CollectedParams { get; set; } = [];

    /// <summary>过期时间点（UTC，到达后等待态自动失效）</summary>
    public DateTime ExpireAt { get; set; }

    /// <summary>更新时间（UTC）</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// 命令多步参数收集结果
/// </summary>
public enum CommandCollectResult
{
    /// <summary>当前无等待中的命令</summary>
    NotFound = 0,

    /// <summary>已收集一个参数，仍在等待后续参数</summary>
    Collected = 1,

    /// <summary>参数已收齐，等待执行</summary>
    Completed = 2,

    /// <summary>等待态已过期（超时清理）</summary>
    Expired = 3,

    /// <summary>等待态已被取消</summary>
    Canceled = 4,
}
