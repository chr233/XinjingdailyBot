using XinjingDaily.Bot.Entry.Entries.Channel;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Service.Services;

/// <summary>
/// 频道管理服务空实现（v3 占位，待实现）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class ChannelService : IChannelService
{
    /// <summary>
    /// 获取全部频道
    /// </summary>
    /// <param name="ct">取消令牌</param>
    /// <returns>频道列表</returns>
    public Task<IReadOnlyList<Channel>> GetAll(CancellationToken ct = default)
    {
        // TODO: 待实现——查询全部频道
        throw new NotImplementedException();
    }

    /// <summary>
    /// 按 Telegram 频道 ID 查询频道
    /// </summary>
    /// <param name="channelId">Telegram 频道 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>匹配的频道；未找到返回 null</returns>
    public Task<Channel?> GetByTelegramId(long channelId, CancellationToken ct = default)
    {
        // TODO: 待实现——按 TelegramId 查询频道
        throw new NotImplementedException();
    }

    /// <summary>
    /// 新增频道
    /// </summary>
    /// <param name="channel">频道实体</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>新增是否成功</returns>
    public Task<bool> Add(Channel channel, CancellationToken ct = default)
    {
        // TODO: 待实现——新增频道并触发 ChannelAdded
        throw new NotImplementedException();
    }

    /// <summary>
    /// 更新频道信息
    /// </summary>
    /// <param name="channel">目标频道实体</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>更新是否成功</returns>
    public Task<bool> Update(Channel channel, CancellationToken ct = default)
    {
        // TODO: 待实现——更新频道信息并触发 ChannelUpdated
        throw new NotImplementedException();
    }

    /// <summary>
    /// 删除频道
    /// </summary>
    /// <param name="channelId">频道 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>删除是否成功</returns>
    public Task<bool> Remove(int channelId, CancellationToken ct = default)
    {
        // TODO: 待实现——删除频道并触发 ChannelRemoved
        throw new NotImplementedException();
    }

    /// <summary>
    /// 将频道设为默认投稿目标
    /// </summary>
    /// <param name="channelId">频道 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>设置是否成功</returns>
    public Task<bool> SetDefault(int channelId, CancellationToken ct = default)
    {
        // TODO: 待实现——设置默认投稿频道
        throw new NotImplementedException();
    }
}
