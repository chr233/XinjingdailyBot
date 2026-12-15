using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net.Http.Headers;
using Telegram.Bot;
using XinjingDaily.Bot.Infrastructure;
using XinjingDaily.Bot.Infrastructure.Utils;

namespace XinjingDaily.Bot.App.Extensions;

/// <summary>
/// Telegram扩展
/// </summary>
public static class TelegramExtension
{
    private const string TelegramClient = "telegram_bot_client";
    private static readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();

    extension(IServiceCollection services)
    {
        /// <summary>
        /// 注册Telegram客户端
        /// </summary>
        /// <param name="services"></param>
        public void AddTelegramBotClient(IConfiguration configuration)
        {
            string publicIdentifier = $"{BuildInfo.AppName}-{BuildInfo.Variant}";

            var appConfig = configuration.Get<AppSettings>();

            int botCount = 0;

            if (appConfig?.Bots?.Count > 0)
            {
                var timeout = Math.Max(30, appConfig.Network.Timeout); // 最小30秒超时

                foreach (var (key, config) in appConfig.Bots)
                {
                    // 校验 BotToken
                    if (string.IsNullOrEmpty(config.Token))
                    {
                        _logger.Warn("Bots.{0}.Token 无效", key);
                        continue;
                    }

                    services.TryAddKeyedTransient<ITelegramBotClient>(key, (sp, _) => {
                        var handler = HttpClientExtension.CreateHttpClientHandler(TelegramClient, config.Proxy);

                        var httpClient = new HttpClient(handler, disposeHandler: false) {
                            BaseAddress = HttpClientExtension.GetBaseAddress(TelegramClient, appConfig.Network.TelegramApi),
                            Timeout = TimeSpan.FromSeconds(timeout),
                        };

                        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(publicIdentifier, BuildInfo.Version));

                        var options = new TelegramBotClientOptions(config.Token, appConfig.Network.TelegramApi, false);
                        var client = new TelegramBotClient(options, httpClient);
                        return client;
                    });

                    botCount++;
                }
            }

            if (botCount == 0)
            {
                _logger.Error("没有任何有效的机器人配置, 请在 config.json 的 Bots 节配置至少一个机器人");
                SystemUtils.Shutdown();
                throw new Exception("");
            }
        }
    }
}
