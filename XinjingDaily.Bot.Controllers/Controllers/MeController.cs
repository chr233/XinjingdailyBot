using Microsoft.AspNetCore.Mvc;
using XinjingDaily.Bot.Controllers.Authorization;
using XinjingDaily.Bot.Controllers.Controllers.Base;
using XinjingDaily.Bot.Controllers.Responses;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Controllers.Controllers;

/// <summary>
/// 用户信息（v3 用户域）
/// </summary>
[ApiController]
[Verify]
public class MeController(
    IUserExpService _userExpService,
    IPointsService _pointsService,
    IUserIdentityService _identityService,
    IShopService _shopService) : AbstractController
{
    /// <summary>
    /// 查询用户个人资料
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <returns>用户实体</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse>> Profile(long userId)
    {
        var user = await _userExpService.GetByTelegramId(userId).ConfigureAwait(false);
        return Ok(new GenericResponse<object?>(200, user));
    }

    /// <summary>
    /// 查询用户经验流水
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <returns>经验流水列表</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse>> Exp(long userId)
    {
        var logs = await _userExpService.GetExpLogs(userId, 1, 20).ConfigureAwait(false);
        return Ok(new GenericResponse<object>(200, logs));
    }

    /// <summary>
    /// 查询用户积分流水
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <returns>积分流水列表</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse>> Points(long userId)
    {
        var logs = await _pointsService.GetPointsLogs(userId, 1, 20).ConfigureAwait(false);
        return Ok(new GenericResponse<object>(200, logs));
    }

    /// <summary>
    /// 查询用户在指定机器人实例下的身份
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="botId">机器人实例 ID</param>
    /// <returns>身份信息</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse>> Identity(long userId, int botId)
    {
        var identity = await _identityService.GetIdentity(userId, botId).ConfigureAwait(false);
        return Ok(new GenericResponse<object>(200, identity));
    }

    /// <summary>
    /// 查询用户背包道具
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <returns>背包道具列表</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse>> Bag(long userId)
    {
        var bag = await _shopService.GetBag(userId, 1, 20).ConfigureAwait(false);
        return Ok(new GenericResponse<object>(200, bag));
    }
}
