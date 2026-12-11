using SqlSugar;
using XinjingDaily.Bot.IRepository.Channel;
using XinjingDaily.Bot.Repository.Base;

namespace XinjingDaily.Bot.Repository.Channel;

/// <summary>
/// 棰戦亾浠撳偍瀹炵幇
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class ChannelRepository(ISqlSugarClient db) : RepositoryInt<global::XinjingDaily.Bot.Entry.Entries.Channel.Channel>(db), IChannelRepository
{
    /// <inheritdoc />
    public async Task<global::XinjingDaily.Bot.Entry.Entries.Channel.Channel?> QueryByChannelIdAsync(long channelId)
    {
        return await Queryable()
            .Where(x => x.ChannelId == channelId)
            .FirstAsync()
            .ConfigureAwait(false);
    }
}
