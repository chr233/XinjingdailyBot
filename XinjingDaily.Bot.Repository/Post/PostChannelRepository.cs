using SqlSugar;
using XinjingDaily.Bot.Entry.Entries.Posts;
using XinjingDaily.Bot.IRepository.Post;
using XinjingDaily.Bot.Repository.Base;

namespace XinjingDaily.Bot.Repository.Post;

/// <summary>
/// 鎶曠棰戦亾鍏宠仈浠撳偍瀹炵幇
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class PostChannelRepository(ISqlSugarClient db) : Repository<PostChannel, (int PostId, int ChannelId)>(db), IPostChannelRepository
{
    /// <inheritdoc />
    public async Task<List<PostChannel>> QueryByPostAsync(int postId)
    {
        return await Queryable()
            .Where(x => x.PostId == postId)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<List<PostChannel>> QueryByChannelAsync(int channelId)
    {
        return await Queryable()
            .Where(x => x.ChannelId == channelId)
            .ToListAsync()
            .ConfigureAwait(false);
    }
}
