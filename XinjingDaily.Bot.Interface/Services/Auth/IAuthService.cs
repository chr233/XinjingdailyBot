namespace XinjingDaily.Bot.Interface.Services;

/// <summary>
/// 登录鉴权服务（v3 用户域，对应设计文档 4.1 网页登录）
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// 为指定 Telegram 用户签发登录码
    /// </summary>
    /// <param name="telegramId">Telegram 用户 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>签发的登录码</returns>
    Task<LoginCode> IssueLoginCode(long telegramId, CancellationToken ct = default);

    /// <summary>
    /// 用登录码换取 JWT 令牌
    /// </summary>
    /// <param name="code">登录码</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>换取的 JWT 令牌</returns>
    Task<JwtToken> ExchangeLoginCode(string code, CancellationToken ct = default);

    /// <summary>
    /// 吊销 JWT 令牌
    /// </summary>
    /// <param name="token">要吊销的令牌</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>吊销是否成功</returns>
    Task<bool> Revoke(string token, CancellationToken ct = default);
}
