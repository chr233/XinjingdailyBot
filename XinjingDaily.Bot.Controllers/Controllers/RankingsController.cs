using Microsoft.AspNetCore.Mvc;
using XinjingDaily.Bot.Controllers.Authorization;
using XinjingDaily.Bot.Controllers.Controllers.Base;
using XinjingDaily.Bot.Controllers.Responses;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Controllers.Controllers;

/// <summary>
/// 榜单（v3 帖子域）
/// </summary>
[ApiController]
[Verify]
public class RankingsController(IRankingService _rankingService) : AbstractController
{
    /// <summary>
    /// 分页查询最新榜单
    /// </summary>
    /// <param name="type">榜单类型（为空表示全部类型）</param>
    /// <param name="page">页码（从 1 开始）</param>
    /// <param name="size">每页条数</param>
    /// <returns>榜单列表</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse>> Latest(RankingType? type = null, int page = 1, int size = 20)
    {
        var rankings = await _rankingService.GetLatest(type, page, size).ConfigureAwait(false);
        return Ok(new GenericResponse<object>(200, rankings));
    }
}
