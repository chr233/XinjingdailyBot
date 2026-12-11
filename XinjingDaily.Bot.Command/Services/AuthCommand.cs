using Telegram.Bot.Types;
using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Bot;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Command.Services;

/// <summary>
/// 登录命令（v3 占位，网页登录换取 JWT）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class AuthCommand(
    ITelegramBotService _botClient,
    IAuthService _authService)
{
    /// <summary>
    /// 获取网页登录码
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("LOGIN", "获取网页登录码")]
    public async Task LoginCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IAuthService 签发登录码并展示给用户
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }
}
