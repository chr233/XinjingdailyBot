namespace XinjingDaily.Bot.Infrastructure.Configs;

/// <summary>
/// 机器人选项
/// </summary>
public sealed record BotConfig
{
    /// <summary>
    /// 运行后是否启用机器人
    /// </summary>
    public bool Enable { get; set; }
    /// <summary>
    /// 机器人Token
    /// </summary>
    public string? Token { get; set; }
    /// <summary>
    /// 机器人网络代理
    /// </summary>
    public string? Proxy { get; set; }
}
