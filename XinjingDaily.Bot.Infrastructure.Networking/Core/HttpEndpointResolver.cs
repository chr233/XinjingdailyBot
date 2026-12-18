namespace XinjingDaily.Bot.Infrastructure.Networking.Core;

public static class HttpEndpointResolver
{
    public static Uri ResolveUri(string name, string? baseUrl)
    {
        if (Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            return uri;
        }
        else
        {
            throw new InvalidOperationException($"{name} 配置的 BaseUrl 无效: {baseUrl}，请检查 Network 节配置");
        }
    }
}