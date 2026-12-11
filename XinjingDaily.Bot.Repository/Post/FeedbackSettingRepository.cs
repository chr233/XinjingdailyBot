using SqlSugar;
using XinjingDaily.Bot.Entry.Entries.Posts;
using XinjingDaily.Bot.IRepository.Post;
using XinjingDaily.Bot.Repository.Base;

namespace XinjingDaily.Bot.Repository.Post;

/// <summary>
/// 鍙嶉璁剧疆浠撳偍瀹炵幇
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class FeedbackSettingRepository(ISqlSugarClient db) : RepositoryInt<FeedbackSetting>(db), IFeedbackSettingRepository
{
}
