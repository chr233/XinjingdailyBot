using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Service.Services;

/// <summary>
/// 实例级身份服务空实现（v3 占位，待实现）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class UserIdentityService : IUserIdentityService
{
    /// <summary>
    /// 获取用户在某机器人实例上的身份
    /// </summary>
    /// <param name="userId">用户主键</param>
    /// <param name="botId">机器人实例 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>实例级身份信息</returns>
    public Task<Identity> GetIdentity(long userId, int botId, CancellationToken ct = default)
    {
        // TODO: 待实现——按用户+机器人实例查询身份
        throw new NotImplementedException();
    }

    /// <summary>
    /// 设置用户在某机器人实例上的身份（需 Admin+ 权限，成功后触发 UserIdentityChanged）
    /// </summary>
    /// <param name="userId">用户主键</param>
    /// <param name="botId">机器人实例 ID</param>
    /// <param name="identity">新的身份信息</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>设置是否成功</returns>
    public Task<bool> SetIdentity(long userId, int botId, Identity identity, CancellationToken ct = default)
    {
        // TODO: 待实现——设置实例级身份并触发 UserIdentityChanged
        throw new NotImplementedException();
    }
}
