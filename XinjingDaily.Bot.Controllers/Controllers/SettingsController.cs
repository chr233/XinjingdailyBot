using Microsoft.AspNetCore.Mvc;
using XinjingDaily.Bot.Controllers.Authorization;
using XinjingDaily.Bot.Controllers.Controllers.Base;
using XinjingDaily.Bot.Controllers.Responses;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Controllers.Controllers;

/// <summary>
/// 机器人设置（v3 设置域）
/// </summary>
[ApiController]
[Verify]
public class SettingsController(ISettingsService _settingsService) : AbstractController
{
    /// <summary>
    /// 获取机器人实例设置
    /// </summary>
    /// <param name="botId">机器人实例 ID</param>
    /// <returns>机器人设置</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse>> Get(int botId)
    {
        var settings = await _settingsService.Get(botId).ConfigureAwait(false);
        return Ok(new GenericResponse<object>(200, settings));
    }

    /// <summary>
    /// 更新机器人实例设置
    /// </summary>
    /// <param name="settings">新的设置</param>
    /// <returns>更新结果</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> Update(BotSettings settings)
    {
        var ok = await _settingsService.Update(settings).ConfigureAwait(false);
        return ok ? Ok(GenericResponse.OkResponse) : Ok(GenericResponse.ParamErrorResponse);
    }
}
