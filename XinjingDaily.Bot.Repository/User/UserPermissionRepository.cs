using SqlSugar;
using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.IRepository.User;
using XinjingDaily.Bot.Repository.Base;

namespace XinjingDaily.Bot.Repository.User;

/// <summary>
/// 鐢ㄦ埛鏉冮檺浠撳偍瀹炵幇
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class UserPermissionRepository(ISqlSugarClient db) : RepositoryInt<UserPermission>(db), IUserPermissionRepository
{
    /// <inheritdoc />
    public async Task<List<UserPermission>> QueryByUserAsync(int userId, int botId)
    {
        return await Queryable()
            .Where(x => x.UserId == userId && x.BotId == botId)
            .ToListAsync()
            .ConfigureAwait(false);
    }
}
