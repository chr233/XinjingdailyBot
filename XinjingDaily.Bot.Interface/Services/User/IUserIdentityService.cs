namespace XinjingDaily.Bot.Interface.Services;

/// <summary>
/// 实例级身份服务（v3 用户域，对应设计文档 4.1 实例级权限）
/// </summary>
public interface IUserIdentityService
{
    /// <summary>
    /// 获取用户在某机器人实例上的身份
    /// </summary>
    /// <param name="userId">用户主键</param>
    /// <param name="botId">机器人实例 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>实例级身份信息</returns>
    Task<Identity> GetIdentity(long userId, int botId, CancellationToken ct = default);

    /// <summary>
    /// 设置用户在某机器人实例上的身份（需 Admin+ 权限，成功后触发 UserIdentityChanged）
    /// </summary>
    /// <param name="userId">用户主键</param>
    /// <param name="botId">机器人实例 ID</param>
    /// <param name="identity">新的身份信息</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>设置是否成功</returns>
    Task<bool> SetIdentity(long userId, int botId, Identity identity, CancellationToken ct = default);
}
