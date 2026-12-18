namespace XinjingDaily.Bot.System.BotCore.Configs;

/// <summary>
/// 机器人选项
/// </summary>
public sealed record BotConfig
{
    /// <summary>
    /// 机器人Token
    /// </summary>
    public string? Token { get; init; }
    /// <summary>
    /// 机器人网络代理
    /// </summary>
    public string? Proxy { get; init; }
    public short Timeout { get; init; } = 30;
    public string? TelegramApi { get; init; }

    public const string DEFAULT_TELEGRAM_API = "https://api.telegram.org";
}
