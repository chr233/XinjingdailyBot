using Microsoft.AspNetCore.Mvc;
using XinjingDaily.Bot.Controllers.Authorization;
using XinjingDaily.Bot.Controllers.Controllers.Base;
using XinjingDaily.Bot.Controllers.Requests;
using XinjingDaily.Bot.Controllers.Responses;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Controllers.Controllers;

/// <summary>
/// 投稿与审核（v3 帖子域）
/// </summary>
[ApiController]
[Verify]
public class PostsController(
    IPostFlowService _postFlowService,
    IReviewService _reviewService) : AbstractController
{
    /// <summary>
    /// 提交投稿（单次投稿）
    /// </summary>
    /// <param name="request">投稿请求（频道、媒体、文本等）</param>
    /// <returns>提交结果</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> Submit(CreatePostRequest request)
    {
        await Task.CompletedTask.ConfigureAwait(false);
        // TODO: 使用 _postFlowService 实现单次投稿
        return Ok(GenericResponse.OkResponse);
    }

    /// <summary>
    /// 分页查询待审核投稿
    /// </summary>
    /// <param name="page">页码（从 1 开始）</param>
    /// <param name="size">每页条数</param>
    /// <returns>待审核投稿列表</returns>
    [HttpGet]
    public async Task<ActionResult<GenericResponse>> Pending(int page = 1, int size = 20)
    {
        var posts = await _reviewService.GetPendingPosts(page, size).ConfigureAwait(false);
        return Ok(new GenericResponse<object>(200, posts));
    }

    /// <summary>
    /// 通过审核并发布投稿
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="channelIds">目标频道 ID 列表</param>
    /// <returns>操作结果</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> Approve(int postId, int[] channelIds)
    {
        // TODO: 从当前登录会话获取审核员身份，替换 null! 占位
        await _reviewService.Approve(postId, null!, channelIds).ConfigureAwait(false);
        return Ok(GenericResponse.OkResponse);
    }

    /// <summary>
    /// 驳回投稿
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="reason">驳回原因</param>
    /// <returns>操作结果</returns>
    [HttpPost]
    public async Task<ActionResult<GenericResponse>> Reject(int postId, string reason)
    {
        // TODO: 从当前登录会话获取审核员身份，替换 null! 占位
        await _reviewService.Reject(postId, null!, reason).ConfigureAwait(false);
        return Ok(GenericResponse.OkResponse);
    }
}
