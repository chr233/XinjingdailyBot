using Telegram.Bot.Types;
using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Bot;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Command.Services;

/// <summary>
/// 广告命令（v3 占位）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class AdCommand(
    ITelegramBotService _botClient,
    IAdService _adService)
{
    /// <summary>
    /// 发布广告
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("AD", "发布广告")]
    public async Task CreateAdCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IAdService 创建广告计划
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }

    /// <summary>
    /// 查看我的广告
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("ADS", "查看我的广告")]
    public async Task ListAdsCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IAdService 查询并展示广告计划列表
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }
}
