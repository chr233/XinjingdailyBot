using Microsoft.AspNetCore.Mvc;
using XinjingDaily.Bot.Controllers.Authorization;
using XinjingDaily.Bot.Controllers.Controllers.Base;
using XinjingDaily.Bot.Controllers.Responses;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Controllers.Controllers;

/// <summary>
/// 广告管理（v3 广告域）
/// </summary>
[ApiController]
[Verify]
public class AdsController(IAdService _adService) : AbstractController
{
    /// <summary>
    /// 创建广告计划
    /// </summary>
    /// <param name="advertiserUserId">广告主用户 ID</param>
    /// <param name="title">广告标题</param>
    /// <param name="content">广告内容</param>
    /// <param name="channelId">投放频道 ID</param>
    /// <param name="startAt">投放开始时间</param>
    /// <param name="endAt">投放结束时间</param>
    /// <returns>创建的广告计划</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> Create(long advertiserUserId, string title, string content, int channelId, DateTime startAt, DateTime endAt)
    {
        var plan = await _adService.CreatePlan(advertiserUserId, title, content, channelId, startAt, endAt).ConfigureAwait(false);
        return Ok(new GenericResponse<object>(200, plan));
    }

    /// <summary>
    /// 分页查询广告主的广告计划
    /// </summary>
    /// <param name="advertiserUserId">广告主用户 ID</param>
    /// <param name="page">页码（从 1 开始）</param>
    /// <param name="size">每页条数</param>
    /// <returns>广告计划列表</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse>> Plans(long advertiserUserId, int page = 1, int size = 20)
    {
        var plans = await _adService.GetPlans(advertiserUserId, page, size).ConfigureAwait(false);
        return Ok(new GenericResponse<object>(200, plans));
    }

    /// <summary>
    /// 激活广告计划
    /// </summary>
    /// <param name="planId">广告计划 ID</param>
    /// <returns>操作结果</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> Activate(int planId)
    {
        var ok = await _adService.Activate(planId).ConfigureAwait(false);
        return ok ? Ok(GenericResponse.OkResponse) : Ok(GenericResponse.ParamErrorResponse);
    }

    /// <summary>
    /// 停用广告计划
    /// </summary>
    /// <param name="planId">广告计划 ID</param>
    /// <returns>操作结果</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> Disable(int planId)
    {
        var ok = await _adService.Disable(planId).ConfigureAwait(false);
        return ok ? Ok(GenericResponse.OkResponse) : Ok(GenericResponse.ParamErrorResponse);
    }
}
