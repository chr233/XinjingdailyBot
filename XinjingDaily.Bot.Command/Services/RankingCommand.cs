using Telegram.Bot.Types;
using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Bot;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Command.Services;

/// <summary>
/// 榜单命令（v3 占位）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class RankingCommand(
    ITelegramBotService _botClient,
    IRankingService _rankingService)
{
    /// <summary>
    /// 查看榜单
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("RANK", "查看榜单")]
    public async Task RankCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IRankingService 查询并展示最新榜单
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }
}
