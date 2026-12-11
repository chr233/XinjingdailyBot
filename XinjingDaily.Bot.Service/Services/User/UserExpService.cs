using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Service.Services;

/// <summary>
/// 用户体系/经验服务空实现（v3 占位，待实现）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class UserExpService : IUserExpService
{
    /// <summary>
    /// 按 Telegram ID 查询用户
    /// </summary>
    /// <param name="telegramId">Telegram 用户 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>匹配的用户实体；未找到返回 null</returns>
    public Task<UserInfo?> GetByTelegramId(long telegramId, CancellationToken ct = default)
    {
        // TODO: 待实现——按 TelegramId 查询用户实体
        throw new NotImplementedException();
    }

    /// <summary>
    /// 按 Telegram ID 查找用户，不存在则注册新用户
    /// </summary>
    /// <param name="telegramId">Telegram 用户 ID</param>
    /// <param name="telegramName">Telegram 用户名（可为空）</param>
    /// <param name="nickName">昵称（可为空）</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>用户实体（已存在或新建）</returns>
    public Task<UserInfo> RegisterOrGet(long telegramId, string? telegramName, string? nickName, CancellationToken ct = default)
    {
        // TODO: 待实现——按 TelegramId 查找用户，不存在则注册新用户
        throw new NotImplementedException();
    }

    /// <summary>
    /// 更新用户资料（昵称/头像）
    /// </summary>
    /// <param name="user">目标用户实体</param>
    /// <param name="nickName">新昵称（可为空表示不修改）</param>
    /// <param name="avatar">新头像标识（可为空表示不修改）</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>更新是否成功</returns>
    public Task<bool> UpdateProfile(UserInfo user, string? nickName, string? avatar, CancellationToken ct = default)
    {
        // TODO: 待实现——更新用户昵称/头像并落库
        throw new NotImplementedException();
    }

    /// <summary>
    /// 判断用户是否被封禁
    /// </summary>
    /// <param name="userId">用户主键</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>是否处于封禁状态</returns>
    public Task<bool> IsBanned(long userId, CancellationToken ct = default)
    {
        // TODO: 待实现——查询用户封禁状态
        throw new NotImplementedException();
    }

    /// <summary>
    /// 增加经验值并触发经验流水与等级事件（UserExpChanged / UserLevelUp）
    /// </summary>
    /// <param name="user">目标用户实体</param>
    /// <param name="delta">经验增量（可为负）</param>
    /// <param name="reason">变动原因说明</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    public Task AddExp(UserInfo user, int delta, string reason, CancellationToken ct = default)
    {
        // TODO: 待实现——增加经验并写经验流水、触发等级事件
        throw new NotImplementedException();
    }

    /// <summary>
    /// 分页查询用户经验流水
    /// </summary>
    /// <param name="userId">用户主键</param>
    /// <param name="page">页码（从 1 开始）</param>
    /// <param name="size">每页条数</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>经验流水列表</returns>
    public Task<IReadOnlyList<ExpLog>> GetExpLogs(long userId, int page, int size, CancellationToken ct = default)
    {
        // TODO: 待实现——分页查询经验流水
        throw new NotImplementedException();
    }
}
