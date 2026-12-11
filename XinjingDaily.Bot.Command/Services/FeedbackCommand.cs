using Telegram.Bot.Types;
using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Bot;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Command.Services;

/// <summary>
/// 反馈命令（v3 占位）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class FeedbackCommand(
    ITelegramBotService _botClient,
    IFeedbackService _feedbackService)
{
    /// <summary>
    /// 查看反馈设置
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("FEEDBACK", "查看反馈设置")]
    public async Task FeedbackSettingsCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IFeedbackService 查询并展示反馈设置
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }
}
