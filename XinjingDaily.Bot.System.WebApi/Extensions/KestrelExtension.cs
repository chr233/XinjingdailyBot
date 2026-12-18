using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using XinjingDaily.Bot.System.WebApi.Configs;

namespace XinjingDaily.Bot.System.WebApi.Extensions;

/// <summary>
/// WebAPI扩展
/// </summary>
public static class KestrelExtension
{
    extension(IWebHostBuilder webHost)
    {
        /// <summary>
        /// 设置Kestrel
        /// </summary>
        /// <param name="webHost"></param>
        public void SetupKestrel()
        {

            webHost.UseKestrel(o => {
                var services = o.ApplicationServices;
                var config = services.GetRequiredService<IOptions<ApiConfig>>().Value;

                // 设置最大文件上传尺寸
                o.Limits.MaxRequestBodySize = config.MaxRequestBodySize;

                // 设置 Http 监听地址
                var port = config.HttpPort;

                if (port < 1024)
                {
                    var _logger = NLog.LogManager.GetCurrentClassLogger();
                    _logger.Warn("Api.Port 不建议低于 1024, 当前设置: {port}", port);
                }

                o.ListenAnyIP(port);
            });
        }
    }
}
