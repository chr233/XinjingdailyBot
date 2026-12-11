using Microsoft.AspNetCore.Mvc;
using XinjingDaily.Bot.Controllers.Authorization;
using XinjingDaily.Bot.Controllers.Controllers.Base;
using XinjingDaily.Bot.Controllers.Responses;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Controllers.Controllers;

/// <summary>
/// 反馈设置（v3 反馈域）
/// </summary>
[ApiController]
[Verify]
public class FeedbackSettingsController(IFeedbackService _feedbackService) : AbstractController
{
    /// <summary>
    /// 获取反馈设置
    /// </summary>
    /// <param name="botId">机器人实例 ID</param>
    /// <returns>反馈设置</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse>> Get(int botId)
    {
        var settings = await _feedbackService.GetSettings(botId).ConfigureAwait(false);
        return Ok(new GenericResponse<object>(200, settings));
    }

    /// <summary>
    /// 更新反馈设置
    /// </summary>
    /// <param name="settings">新的设置</param>
    /// <returns>操作结果</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> Update(global::XinjingDaily.Bot.Entry.Entries.Posts.FeedbackSetting settings)
    {
        var ok = await _feedbackService.UpdateSettings(settings).ConfigureAwait(false);
        return ok ? Ok(GenericResponse.OkResponse) : Ok(GenericResponse.ParamErrorResponse);
    }

    /// <summary>
    /// 手动触发反馈扫描
    /// </summary>
    /// <returns>操作结果</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> Scan()
    {
        await _feedbackService.Scan(DateTime.UtcNow).ConfigureAwait(false);
        return Ok(GenericResponse.OkResponse);
    }
}
