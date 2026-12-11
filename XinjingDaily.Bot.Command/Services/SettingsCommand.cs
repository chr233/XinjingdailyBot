using Telegram.Bot.Types;
using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Bot;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Command.Services;

/// <summary>
/// 设置命令（v3 占位）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class SettingsCommand(
    ITelegramBotService _botClient,
    ISettingsService _settingsService)
{
    /// <summary>
    /// 查看机器人设置
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("SETTINGS", "查看机器人设置")]
    public async Task Settings(UserInfo userInfo, Message message)
    {
        // TODO: 接入 ISettingsService 查询并展示当前机器人设置
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }
}
