using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using XinjingDaily.Bot.Controllers.Controllers.Base;
using XinjingDaily.Bot.Controllers.Responses;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Controllers.Controllers;

/// <summary>
/// 登录鉴权（v3 网页登录）
/// </summary>
[ApiController]
[AllowAnonymous]
public class AuthController(IAuthService _authService) : AbstractController
{
    /// <summary>
    /// 发起登录：为指定 Telegram 用户签发登录码
    /// </summary>
    /// <param name="telegramId">Telegram 用户 ID</param>
    /// <returns>包含登录码的响应</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse<string>>> Login(long telegramId)
    {
        var code = await _authService.IssueLoginCode(telegramId).ConfigureAwait(false);
        return Ok(new GenericResponse<string>(200, code.Code));
    }

    /// <summary>
    /// 兑换 JWT：用登录码换取访问令牌
    /// </summary>
    /// <param name="code">登录码</param>
    /// <returns>包含 JWT 令牌的响应</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse<string>>> Exchange(string code)
    {
        var token = await _authService.ExchangeLoginCode(code).ConfigureAwait(false);
        return Ok(new GenericResponse<string>(200, token.Token));
    }
}
