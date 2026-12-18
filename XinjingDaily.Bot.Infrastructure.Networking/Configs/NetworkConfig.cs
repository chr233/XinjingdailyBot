namespace XinjingDaily.Bot.Infrastructure.Network.Configs;

/// <summary>
/// GitHub选项
/// </summary>
public sealed record NetworkConfig
{
    public string? WebProxy { get; init; }

    /// <summary>
    /// GitHub Api地址
    /// </summary>
    public string GitHubApi { get; init; } = "https://api.github.com/";

    /// <summary>
    /// IpInfo Api地址
    /// </summary>
    public string IpInfoApi { get; init; } = "https://ipinfo.io/";

    /// <summary>
    /// IpInfo Token
    /// </summary>
    public string? IpInfoToken { get; init; }

    /// <summary>
    /// Api超时时间
    /// </summary>
    public int Timeout { get; init; } = 60;
}
