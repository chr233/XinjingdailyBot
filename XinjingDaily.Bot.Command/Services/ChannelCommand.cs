using Telegram.Bot.Types;
using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Bot;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Command.Services;

/// <summary>
/// 频道管理命令（v3 占位）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class ChannelCommand(
    ITelegramBotService _botClient,
    IChannelService _channelService)
{
    /// <summary>
    /// 查看频道列表
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("CHANNELS", "查看频道列表")]
    public async Task ChannelsCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IChannelService 查询并展示频道列表
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }

    /// <summary>
    /// 添加频道
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("ADDCHANNEL", "添加频道")]
    public async Task AddChannelCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IChannelService 添加频道
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }

    /// <summary>
    /// 移除频道
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("RMCHANNEL", "移除频道")]
    public async Task RemoveChannelCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IChannelService 移除频道
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }

    /// <summary>
    /// 设置默认频道
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("SETDEFAULT", "设置默认频道")]
    public async Task SetDefaultCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IChannelService 设置默认投稿频道
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }
}
