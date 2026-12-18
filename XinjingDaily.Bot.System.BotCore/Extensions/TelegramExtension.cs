using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using Telegram.Bot;
using XinjingDaily.Bot.Infrastructure;
using XinjingDaily.Bot.Infrastructure.Networking.Core;
using XinjingDaily.Bot.Infrastructure.Utils;
using XinjingDaily.Bot.System.BotCore.Configs;

namespace XinjingDaily.Bot.System.BotCore.Extensions;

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

            var appConfig = configuration.Get<Dictionary<string, BotConfig>>();

            int botCount = 0;

            if (appConfig?.Count > 0)
            {
                foreach (var (key, config) in appConfig)
                {
                    // 校验 BotToken
                    if (string.IsNullOrEmpty(config.Token))
                    {
                        _logger.Warn("Bots.{0}.Token 无效", key);
                        continue;
                    }

                    var timeout = Math.Max(config.Timeout, 30u); // 最小 1 秒

                    var telegramApi = config.TelegramApi ?? BotConfig.DEFAULT_TELEGRAM_API;

                    services.AddKeyedSingleton<ITelegramBotClient>(key, (sp, _) => {
                        var handler = HttpMessageHandlerFactory.Create(TelegramClient, config.Proxy);

                        var httpClient = new HttpClient(handler, disposeHandler: false) {
                            BaseAddress = HttpEndpointResolver.ResolveUri(TelegramClient, telegramApi),
                            Timeout = TimeSpan.FromSeconds(timeout),
                        };

                        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(publicIdentifier, BuildInfo.Version));

                        var options = new TelegramBotClientOptions(config.Token, telegramApi, false);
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
