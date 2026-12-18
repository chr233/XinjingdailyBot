using MessagePipe;
using Microsoft.Extensions.DependencyInjection;

namespace XinjingDaily.Bot.System.BotCore.Extensions;

/// <summary>
/// SignalR扩展
/// </summary>
public static class MessagePipeExtension
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// 添加SignalR服务
        /// </summary>
        /// <param name="services"></param>
        public void AddMessagePipeEx()
        {
            var options = new MessagePipeOptions();


            services.AddMessagePipe(static o => {
                //o.EnableAutoRegistration = false;

            });//.AddMessagePackProtocol();
        }
    }
}