using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.IRepository.Base;

namespace XinjingDaily.Bot.IRepository.User;

/// <summary>
/// 鐢ㄦ埛鏉冮檺浠撳偍鎺ュ彛
/// </summary>
public interface IUserPermissionRepository : IRepositoryInt<UserPermission>
{
    /// <summary>
    /// 鏌ヨ鐢ㄦ埛鍦ㄦ寚瀹?Bot 涓嬬殑鏉冮檺
    /// </summary>
    Task<List<UserPermission>> QueryByUserAsync(int userId, int botId);
}
