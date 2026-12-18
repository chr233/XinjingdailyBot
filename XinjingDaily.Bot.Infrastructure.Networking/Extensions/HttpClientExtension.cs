using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using XinjingDaily.Bot.Infrastructure.Network.Configs;
using XinjingDaily.Bot.Infrastructure.Networking.Core;

namespace XinjingDaily.Bot.Infrastructure.Networking.Extensions;

/// <summary>
/// HttpClient扩展
/// </summary>
public static class HttpClientExtension
{
    private const string GitHubClient = "github_client";
    private const string IpInfoClient = "ipinfo_client";
    private const string StatisticClient = "statistic_client";

    extension(IServiceCollection services)
    {
        /// <summary>
        /// 注册HttpClient
        /// </summary>
        /// <param name="services"></param>
        public void AddHttpClients()
        {
            string publicIdentifier = $"{BuildInfo.AppName}-{BuildInfo.Variant}";

            services.AddHttpClient(GitHubClient, (serviceProvider, httpClient) => {
                var config = serviceProvider.GetRequiredService<IOptions<NetworkConfig>>().Value;
                httpClient.BaseAddress = HttpEndpointResolver.ResolveUri(GitHubClient, config.GitHubApi);
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(publicIdentifier, BuildInfo.Version));
            }).ConfigurePrimaryHttpMessageHandler(serviceProvider => {
                var config = serviceProvider.GetRequiredService<IOptions<NetworkConfig>>().Value;
                string? proxy = config.WebProxy;
                return HttpMessageHandlerFactory.Create(GitHubClient, proxy, null);
            }).RemoveAllLoggers();

            services.AddHttpClient(IpInfoClient, (serviceProvider, httpClient) => {
                var config = serviceProvider.GetRequiredService<IOptions<NetworkConfig>>().Value;
                httpClient.BaseAddress = HttpEndpointResolver.ResolveUri(IpInfoClient, config.IpInfoApi);
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(publicIdentifier, BuildInfo.Version));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", config.IpInfoToken);
            }).ConfigurePrimaryHttpMessageHandler(serviceProvider => {
                var config = serviceProvider.GetRequiredService<IOptions<NetworkConfig>>().Value;
                string? proxy = config.WebProxy;
                return HttpMessageHandlerFactory.Create(IpInfoClient, proxy);
            }).RemoveAllLoggers();

            services.AddHttpClient(StatisticClient, (serviceProvider, httpClient) => {
                httpClient.BaseAddress = HttpEndpointResolver.ResolveUri(StatisticClient, "https://asfe.chrxw.com/");
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(publicIdentifier, BuildInfo.Version));
            }).ConfigurePrimaryHttpMessageHandler(serviceProvider => {
                var config = serviceProvider.GetRequiredService<IOptions<NetworkConfig>>().Value;
                string? proxy = config.WebProxy;
                return HttpMessageHandlerFactory.Create(StatisticClient, proxy);
            }).RemoveAllLoggers();
        }
    }
}
