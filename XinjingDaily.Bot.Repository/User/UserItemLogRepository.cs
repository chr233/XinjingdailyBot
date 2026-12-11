using SqlSugar;
using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.IRepository.User;
using XinjingDaily.Bot.Repository.Base;

namespace XinjingDaily.Bot.Repository.User;

/// <summary>
/// 鐢ㄦ埛閬撳叿鍙樺姩娴佹按浠撳偍瀹炵幇
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class UserItemLogRepository(ISqlSugarClient db) : RepositoryLong<UserItemLog>(db), IUserItemLogRepository
{
}
