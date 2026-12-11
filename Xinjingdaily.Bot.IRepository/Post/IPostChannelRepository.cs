using XinjingDaily.Bot.Entry.Entries.Posts;
using XinjingDaily.Bot.IRepository.Base;

namespace XinjingDaily.Bot.IRepository.Post;

/// <summary>
/// 鎶曠棰戦亾鍏宠仈浠撳偍鎺ュ彛
/// </summary>
public interface IPostChannelRepository : IRepository<PostChannel, (int PostId, int ChannelId)>
{
    /// <summary>
    /// 鎸夋姇绋挎煡璇㈠叧鑱旈閬?    /// </summary>
    Task<List<PostChannel>> QueryByPostAsync(int postId);

    /// <summary>
    /// 鎸夐閬撴煡璇㈠叧鑱旀姇绋?    /// </summary>
    Task<List<PostChannel>> QueryByChannelAsync(int channelId);
}
