using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Service.Services;

/// <summary>
/// 登录鉴权服务空实现（v3 占位，待实现）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class AuthService : IAuthService
{
    /// <summary>
    /// 为指定 Telegram 用户签发登录码
    /// </summary>
    /// <param name="telegramId">Telegram 用户 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>签发的登录码</returns>
    public Task<LoginCode> IssueLoginCode(long telegramId, CancellationToken ct = default)
    {
        // TODO: 待实现——生成登录码并写入 Redis（CommandWaitCache 键空间）
        throw new NotImplementedException();
    }

    /// <summary>
    /// 用登录码换取 JWT 令牌
    /// </summary>
    /// <param name="code">登录码</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>换取的 JWT 令牌</returns>
    public Task<JwtToken> ExchangeLoginCode(string code, CancellationToken ct = default)
    {
        // TODO: 待实现——校验登录码并签发 JWT 令牌
        throw new NotImplementedException();
    }

    /// <summary>
    /// 吊销 JWT 令牌
    /// </summary>
    /// <param name="token">要吊销的令牌</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>吊销是否成功</returns>
    public Task<bool> Revoke(string token, CancellationToken ct = default)
    {
        // TODO: 待实现——将令牌加入黑名单
        throw new NotImplementedException();
    }
}
