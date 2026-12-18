using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace XinjingDaily.Bot.Infrastructure.Networking.Core;

public static class HttpMessageHandlerFactory
{
    private const DecompressionMethods DefaultDecompressMethod =
        DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli;

    public static HttpMessageHandler Create(string name, string? proxyAddress, ILogger? logger = null)
    {
        logger ??= NullLogger.Instance;
        var proxy = CreateProxy(proxyAddress, logger);
        if (proxy is null || string.IsNullOrEmpty(proxyAddress))
        {
            return new HttpClientHandler { AutomaticDecompression = DefaultDecompressMethod };
        }

        if (proxyAddress.StartsWith("socks", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogInformation("{Name} 已配置 Socks 代理: {Proxy}", name, proxyAddress);
            return new SocketsHttpHandler { AutomaticDecompression = DefaultDecompressMethod, Proxy = proxy, UseProxy = true };
        }
        if (proxyAddress.StartsWith("http", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogInformation("{Name} 已配置 Http 代理: {Proxy}", name, proxyAddress);
            return new HttpClientHandler { AutomaticDecompression = DefaultDecompressMethod, Proxy = proxy, UseProxy = true };
        }

        logger.LogWarning("{Name} 无效的代理类型: {Proxy}", name, proxyAddress);
        return new HttpClientHandler { AutomaticDecompression = DefaultDecompressMethod };
    }

    public static HttpMessageHandler Create(CookieContainer cookieContainer, string? proxy, ILogger? logger = null)
    {
        logger ??= NullLogger.Instance;
        var webProxy = CreateProxy(proxy, logger);
        return new HttpClientHandler {
            CookieContainer = cookieContainer,
            AutomaticDecompression = DefaultDecompressMethod,
            UseProxy = webProxy is not null,
            Proxy = webProxy,
        };
    }

    private static WebProxy? CreateProxy(string? proxy, ILogger logger)
    {
        if (string.IsNullOrEmpty(proxy)) return null;
        if (!Uri.TryCreate(proxy, UriKind.Absolute, out var uri))
        {
            logger.LogWarning("代理地址无效: {Proxy}", proxy);
            return null;
        }
        return new WebProxy(uri) { Address = uri };
    }
}