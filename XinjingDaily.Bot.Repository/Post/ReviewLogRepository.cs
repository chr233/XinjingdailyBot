using SqlSugar;
using XinjingDaily.Bot.Entry.Entries.Posts;
using XinjingDaily.Bot.IRepository.Post;
using XinjingDaily.Bot.Repository.Base;

namespace XinjingDaily.Bot.Repository.Post;

/// <summary>
/// 瀹℃牳璁板綍浠撳偍瀹炵幇
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class ReviewLogRepository(ISqlSugarClient db) : RepositoryLong<ReviewLog>(db), IReviewLogRepository
{
}
