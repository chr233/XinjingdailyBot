using SqlSugar;
using XinjingDaily.Bot.Entry.Entries.Posts;
using XinjingDaily.Bot.IRepository.Post;
using XinjingDaily.Bot.Repository.Base;

namespace XinjingDaily.Bot.Repository.Post;

/// <summary>
/// 鎺掕姒滀粨鍌ㄥ疄鐜?/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class RankingRepository(ISqlSugarClient db) : RepositoryInt<Ranking>(db), IRankingRepository
{
}
