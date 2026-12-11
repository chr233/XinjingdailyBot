using SqlSugar;
using XinjingDaily.Bot.Entry.Entries.Posts;
using XinjingDaily.Bot.IRepository.Post;
using XinjingDaily.Bot.Repository.Base;

namespace XinjingDaily.Bot.Repository.Post;

/// <summary>
/// 鎶曠缁熻浠撳偍瀹炵幇
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class PostStatRepository(ISqlSugarClient db) : RepositoryLong<PostStat>(db), IPostStatRepository
{
}
