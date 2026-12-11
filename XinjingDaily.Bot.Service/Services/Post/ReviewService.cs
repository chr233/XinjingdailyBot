using XinjingDaily.Bot.Entry.Entries.Posts;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Service.Services;

/// <summary>
/// 审核服务空实现（v3 占位，待实现）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class ReviewService : IReviewService
{
    /// <summary>
    /// 分配审核任务给指定审核员
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="reviewer">审核员用户实体</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>创建的审核记录</returns>
    public Task<ReviewLog> Assign(int postId, global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo reviewer, CancellationToken ct = default)
    {
        // TODO: 待实现——创建审核记录并通知审核员
        throw new NotImplementedException();
    }

    /// <summary>
    /// 通过审核并发布到指定频道（触发 PostApproved）
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="reviewer">审核员用户实体</param>
    /// <param name="channelIds">目标频道 ID 列表</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    public Task Approve(int postId, global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo reviewer, int[] channelIds, CancellationToken ct = default)
    {
        // TODO: 待实现——发布投稿到目标频道并触发 PostApproved
        throw new NotImplementedException();
    }

    /// <summary>
    /// 驳回投稿（触发 PostRejected）
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="reviewer">审核员用户实体</param>
    /// <param name="reason">驳回原因</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    public Task Reject(int postId, global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo reviewer, string reason, CancellationToken ct = default)
    {
        // TODO: 待实现——驳回投稿并触发 PostRejected
        throw new NotImplementedException();
    }

    /// <summary>
    /// 跳过审核（转交其他审核员）
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="reviewer">审核员用户实体</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    public Task Skip(int postId, global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo reviewer, CancellationToken ct = default)
    {
        // TODO: 待实现——跳过当前审核并将任务转交其他审核员
        throw new NotImplementedException();
    }

    /// <summary>
    /// 分页查询待审核投稿列表
    /// </summary>
    /// <param name="page">页码（从 1 开始）</param>
    /// <param name="size">每页条数</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>待审核投稿列表</returns>
    public Task<IReadOnlyList<PostInfo>> GetPendingPosts(int page, int size, CancellationToken ct = default)
    {
        // TODO: 待实现——分页查询待审核投稿
        throw new NotImplementedException();
    }

    /// <summary>
    /// 提醒超时未处理的审核任务
    /// </summary>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    public Task RemindTimeout(CancellationToken ct = default)
    {
        // TODO: 待实现——扫描超时审核任务并发送提醒
        throw new NotImplementedException();
    }
}
