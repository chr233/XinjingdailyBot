using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using XinjingDaily.Bot.Entry.Entries.Channel;
using XinjingDaily.Bot.Entry.Entries.Posts;
using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.SignalR;

/// <summary>
/// Bot RPC Hub（v3 SignalR 域，对应设计文档 7.3，客户端向机器人发起 RPC）
/// </summary>
public class BotRpcHub(
    ILogger<BotRpcHub> _logger,
    IUserExpService _userExpService,
    IPostFlowService _postFlowService,
    IReviewService _reviewService,
    IChannelService _channelService,
    IRankingService _rankingService,
    IFeedbackService _feedbackService) : Hub
{
    #region 客户端校验
    // TODO: 接入 IAuthService.JwtToken 校验，注册连接用户
    //public override async Task OnConnectedAsync()
    //{
    //    ...
    //    await base.OnConnectedAsync().ConfigureAwait(false);
    //}
    #endregion

    /// <summary>
    /// 查询用户信息
    /// </summary>
    /// <param name="telegramId">Telegram 用户 ID</param>
    /// <returns>包含用户信息的 RPC 结果</returns>
    public async Task<RpcResult<UserInfo?>> GetUser(long telegramId)
    {
        try
        {
            var user = await _userExpService.GetByTelegramId(telegramId).ConfigureAwait(false);
            return RpcResult<UserInfo?>.Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetUser 失败");
            return RpcResult<UserInfo?>.Fail(ex.Message);
        }
    }

    /// <summary>
    /// 创建投稿
    /// </summary>
    /// <param name="userId">投稿用户 ID</param>
    /// <param name="text">投稿文本</param>
    /// <param name="mediaFileId">媒体文件 ID（可空）</param>
    /// <returns>包含投稿信息的 RPC 结果</returns>
    public async Task<RpcResult<PostInfo?>> CreatePost(long userId, string? text, string? mediaFileId)
    {
        try
        {
            var user = await _userExpService.GetByTelegramId(userId).ConfigureAwait(false);
            if (user == null)
            {
                return RpcResult<PostInfo?>.Fail("用户不存在");
            }
            var media = string.IsNullOrEmpty(mediaFileId)
                ? []
                : new[] { new MediaItem(mediaFileId, null, null) };
            // TODO: 由调用方传入投稿目标频道，替换 null! 占位
            var post = await _postFlowService.SubmitOnce(user, null!, media, text).ConfigureAwait(false);
            return RpcResult<PostInfo?>.Ok(post);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreatePost 失败");
            return RpcResult<PostInfo?>.Fail(ex.Message);
        }
    }

    /// <summary>
    /// 审核通过并发布投稿
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="channelIds">目标频道 ID 列表</param>
    /// <returns>RPC 结果（成功时 Data 为 null）</returns>
    public async Task<RpcResult<PostInfo?>> ApprovePost(int postId, int[] channelIds)
    {
        try
        {
            // TODO: 从 RPC 会话获取审核员身份，替换 null! 占位
            await _reviewService.Approve(postId, null!, channelIds).ConfigureAwait(false);
            return RpcResult<PostInfo?>.Ok(null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ApprovePost 失败");
            return RpcResult<PostInfo?>.Fail(ex.Message);
        }
    }

    /// <summary>
    /// 更新频道信息
    /// </summary>
    /// <param name="channelId">频道 Telegram ID</param>
    /// <param name="name">新频道名称（可空）</param>
    /// <param name="isEnabled">是否启用</param>
    /// <returns>更新后的频道信息</returns>
    public async Task<RpcResult<Channel?>> UpdateChannel(long channelId, string? name, bool isEnabled)
    {
        try
        {
            // TODO: 调用 IChannelService 实际执行更新，当前仅返回查询结果
            var channel = await _channelService.GetByTelegramId(channelId).ConfigureAwait(false);
            return RpcResult<Channel?>.Ok(channel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "UpdateChannel 失败");
            return RpcResult<Channel?>.Fail(ex.Message);
        }
    }

    /// <summary>
    /// 获取指定类型的最新榜单
    /// </summary>
    /// <param name="type">榜单类型</param>
    /// <returns>包含榜单的 RPC 结果</returns>
    public async Task<RpcResult<Ranking?>> GetLatestRanking(RankingType type)
    {
        try
        {
            // TODO: 计算当前生效榜单周期，替代固定取 UtcNow 的占位逻辑
            var ranking = await _rankingService.GetByPeriod(type, DateTime.UtcNow).ConfigureAwait(false);
            return RpcResult<Ranking?>.Ok(ranking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetLatestRanking 失败");
            return RpcResult<Ranking?>.Fail(ex.Message);
        }
    }

    /// <summary>
    /// 获取反馈设置
    /// </summary>
    /// <param name="botId">机器人实例 ID</param>
    /// <returns>包含反馈设置的 RPC 结果</returns>
    public async Task<RpcResult<FeedbackSetting?>> GetFeedbackSettings(int botId)
    {
        try
        {
            var settings = await _feedbackService.GetSettings(botId).ConfigureAwait(false);
            return RpcResult<FeedbackSetting?>.Ok(settings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetFeedbackSettings 失败");
            return RpcResult<FeedbackSetting?>.Fail(ex.Message);
        }
    }
}
