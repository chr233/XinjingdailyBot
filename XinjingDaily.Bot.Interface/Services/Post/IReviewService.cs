using XinjingDaily.Bot.Entry.Entries.Posts;

namespace XinjingDaily.Bot.Interface.Services;

/// <summary>
/// 审核服务（v3 帖子域，对应设计文档 4.4 审核流程）
/// </summary>
public interface IReviewService
{
    /// <summary>
    /// 分配审核任务给指定审核员
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="reviewer">审核员用户实体</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>创建的审核记录</returns>
    Task<ReviewLog> Assign(int postId, global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo reviewer, CancellationToken ct = default);

    /// <summary>
    /// 通过审核并发布到指定频道（触发 PostApproved）
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="reviewer">审核员用户实体</param>
    /// <param name="channelIds">目标频道 ID 列表</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    Task Approve(int postId, global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo reviewer, int[] channelIds, CancellationToken ct = default);

    /// <summary>
    /// 驳回投稿（触发 PostRejected）
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="reviewer">审核员用户实体</param>
    /// <param name="reason">驳回原因</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    Task Reject(int postId, global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo reviewer, string reason, CancellationToken ct = default);

    /// <summary>
    /// 跳过审核（转交其他审核员）
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="reviewer">审核员用户实体</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    Task Skip(int postId, global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo reviewer, CancellationToken ct = default);

    /// <summary>
    /// 分页查询待审核投稿列表
    /// </summary>
    /// <param name="page">页码（从 1 开始）</param>
    /// <param name="size">每页条数</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>待审核投稿列表</returns>
    Task<IReadOnlyList<PostInfo>> GetPendingPosts(int page, int size, CancellationToken ct = default);

    /// <summary>
    /// 提醒超时未处理的审核任务
    /// </summary>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    Task RemindTimeout(CancellationToken ct = default);
}
