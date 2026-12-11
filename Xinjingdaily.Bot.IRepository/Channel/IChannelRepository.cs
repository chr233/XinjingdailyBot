using XinjingDaily.Bot.Entry.Entries.Channel;
using XinjingDaily.Bot.IRepository.Base;

namespace XinjingDaily.Bot.IRepository.Channel;

/// <summary>
/// 棰戦亾浠撳偍鎺ュ彛
/// </summary>
public interface IChannelRepository : IRepositoryInt<global::XinjingDaily.Bot.Entry.Entries.Channel.Channel>
{
    /// <summary>
    /// 鎸?Telegram 棰戦亾 ID 鏌ヨ
    /// </summary>
    Task<global::XinjingDaily.Bot.Entry.Entries.Channel.Channel?> QueryByChannelIdAsync(long channelId);
}
