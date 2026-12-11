namespace XinjingDaily.Bot.Interface.Services;

/// <summary>
/// 频道管理服务（v3 频道域，对应设计文档 4.5 频道管理）
/// </summary>
public interface IChannelService
{
    /// <summary>
    /// 获取全部频道
    /// </summary>
    /// <param name="ct">取消令牌</param>
    /// <returns>频道列表</returns>
    Task<IReadOnlyList<global::XinjingDaily.Bot.Entry.Entries.Channel.Channel>> GetAll(CancellationToken ct = default);

    /// <summary>
    /// 按 Telegram 频道 ID 查询频道
    /// </summary>
    /// <param name="channelId">Telegram 频道 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>匹配的频道；未找到返回 null</returns>
    Task<global::XinjingDaily.Bot.Entry.Entries.Channel.Channel?> GetByTelegramId(long channelId, CancellationToken ct = default);

    /// <summary>
    /// 新增频道
    /// </summary>
    /// <param name="channel">频道实体</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>新增是否成功</returns>
    Task<bool> Add(global::XinjingDaily.Bot.Entry.Entries.Channel.Channel channel, CancellationToken ct = default);

    /// <summary>
    /// 更新频道信息
    /// </summary>
    /// <param name="channel">目标频道实体</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>更新是否成功</returns>
    Task<bool> Update(global::XinjingDaily.Bot.Entry.Entries.Channel.Channel channel, CancellationToken ct = default);

    /// <summary>
    /// 删除频道
    /// </summary>
    /// <param name="channelId">频道 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>删除是否成功</returns>
    Task<bool> Remove(int channelId, CancellationToken ct = default);

    /// <summary>
    /// 将频道设为默认投稿目标
    /// </summary>
    /// <param name="channelId">频道 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>设置是否成功</returns>
    Task<bool> SetDefault(int channelId, CancellationToken ct = default);
}
