using Telegram.Bot.Types;
using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.Infrastructure.Attribute;
using XinjingDaily.Bot.Interface.Bot;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Command.Services;

/// <summary>
/// 用户相关命令（v3 占位）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class UserCommand(
    ITelegramBotService _botClient,
    IUserExpService _userExpService,
    IPointsService _pointsService,
    IUserIdentityService _identityService,
    IShopService _shopService)
{
    /// <summary>
    /// 查看个人信息
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("PROFILE", "查看个人信息")]
    public async Task ProfileCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IUserExpService 查询并展示用户资料
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }

    /// <summary>
    /// 查看经验值
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("EXP", "查看经验值")]
    public async Task ExpCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IUserExpService 查询并展示经验流水
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }

    /// <summary>
    /// 查看积分
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("POINTS", "查看积分")]
    public async Task PointsCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IPointsService 查询并展示积分流水
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }

    /// <summary>
    /// 查看背包
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("BAG", "查看背包")]
    public async Task BagCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IShopService 查询并展示背包道具
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }

    /// <summary>
    /// 查看身份
    /// </summary>
    /// <param name="userInfo">发起命令的用户信息</param>
    /// <param name="message">原始命令消息</param>
    [TextCommand("IDENTITY", "查看身份")]
    public async Task IdentityCommand(UserInfo userInfo, Message message)
    {
        // TODO: 接入 IUserIdentityService 查询并展示身份信息
        await _botClient.AutoReply("功能开发中", message).ConfigureAwait(false);
    }
}
