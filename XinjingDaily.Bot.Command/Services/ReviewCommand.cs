using Telegram.Bot.Types;
using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Bot;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Command.Services;

/// <summary>
/// 审核命令（v3 占位）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class ReviewCommand(
    ITelegramBotService _botClient,
    IReviewService _reviewService)
{
    /// <summary>
    /// 查看待审核投稿
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("PENDING", "查看待审核投稿")]
    public async Task PendingCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IReviewService 查询并展示待审核投稿
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }

    /// <summary>
    /// 通过投稿
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("APPROVE", "通过投稿")]
    public async Task ApproveCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IReviewService 执行投稿审核通过
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }

    /// <summary>
    /// 拒绝投稿
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("REJECT", "拒绝投稿")]
    public async Task RejectCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IReviewService 执行投稿驳回
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }
}
