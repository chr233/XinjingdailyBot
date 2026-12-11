using Microsoft.AspNetCore.Mvc;
using XinjingDaily.Bot.Controllers.Authorization;
using XinjingDaily.Bot.Controllers.Controllers.Base;
using XinjingDaily.Bot.Controllers.Responses;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Controllers.Controllers;

/// <summary>
/// 频道管理（v3 频道域）
/// </summary>
[ApiController]
[Verify]
public class ChannelsController(IChannelService _channelService) : AbstractController
{
    /// <summary>
    /// 获取全部频道
    /// </summary>
    /// <returns>频道列表</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse>> List()
    {
        var channels = await _channelService.GetAll().ConfigureAwait(false);
        return Ok(new GenericResponse<object>(200, channels));
    }

    /// <summary>
    /// 新增频道
    /// </summary>
    /// <param name="channel">频道实体</param>
    /// <returns>操作结果</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> Add(global::XinjingDaily.Bot.Entry.Entries.Channel.Channel channel)
    {
        var ok = await _channelService.Add(channel).ConfigureAwait(false);
        return ok ? Ok(GenericResponse.OkResponse) : Ok(GenericResponse.ParamErrorResponse);
    }

    /// <summary>
    /// 更新频道信息
    /// </summary>
    /// <param name="channel">目标频道实体</param>
    /// <returns>操作结果</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> Update(global::XinjingDaily.Bot.Entry.Entries.Channel.Channel channel)
    {
        var ok = await _channelService.Update(channel).ConfigureAwait(false);
        return ok ? Ok(GenericResponse.OkResponse) : Ok(GenericResponse.ParamErrorResponse);
    }

    /// <summary>
    /// 删除频道
    /// </summary>
    /// <param name="channelId">频道 ID</param>
    /// <returns>操作结果</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> Remove(int channelId)
    {
        var ok = await _channelService.Remove(channelId).ConfigureAwait(false);
        return ok ? Ok(GenericResponse.OkResponse) : Ok(GenericResponse.ParamErrorResponse);
    }

    /// <summary>
    /// 将频道设为默认投稿目标
    /// </summary>
    /// <param name="channelId">频道 ID</param>
    /// <returns>操作结果</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> SetDefault(int channelId)
    {
        var ok = await _channelService.SetDefault(channelId).ConfigureAwait(false);
        return ok ? Ok(GenericResponse.OkResponse) : Ok(GenericResponse.ParamErrorResponse);
    }
}
