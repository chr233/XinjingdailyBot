using XinjingDaily.Bot.Infrastructure;

namespace XinjingDaily.Bot.System.WebApi.Configs;

public sealed record ApiConfig
{
    public bool Debug { get; init; } = BuildInfo.IsDebug;
    public bool Swagger { get; init; } = BuildInfo.IsDebug;
    public int HttpPort { get; init; } = 8235;

    public long MaxRequestBodySize { get; init; } = 10 * 1024 * 1024; // 10MB
}
