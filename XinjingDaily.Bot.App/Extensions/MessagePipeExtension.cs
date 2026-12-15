using MessagePipe;
using XinjingDaily.Bot.SignalR;

namespace XinjingDaily.Bot.App.Extensions;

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


            services.AddMessagePipe(options => {
            });//.AddMessagePackProtocol();
        }
    }

   
}